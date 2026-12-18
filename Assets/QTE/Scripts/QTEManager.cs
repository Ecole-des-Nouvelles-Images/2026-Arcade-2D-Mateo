using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class QTEManager : MonoBehaviour
{
    [Header("Difficulty")] 
    [SerializeField] private AnimationCurve _difficultyOverTime;
    [SerializeField] private AnimationCurve _spawnInterval;
    [SerializeField] private AnimationCurve _chainAmount;

    [Header("Sprites")] 
    [SerializeField] private Sprite[] _targetSprites = new Sprite[2];
    [SerializeField] private Sprite[] _ringSprites = new Sprite[2];

    [Header("References")] 
    [SerializeField] private Animator _playersAnimator;
    [SerializeField] private GameObject _qtePrefab;
    [SerializeField] private List<QTEData> _qteGamepadDatas;
    [SerializeField] private List<QTEData> _qteKeyboardDatas;
    
    [Header("Spawn")]
    [SerializeField] private List<Transform> _qtePlayer1SpawnAreas;
    [SerializeField] private List<Transform> _qtePlayer2SpawnAreas;
    [SerializeField] private Transform[] _perfTextSpawnPoints = new Transform[2]; 

    public static List<QTE> spawnedQTE = new();
    public static Action<int, bool> OnKeybindPressed;

    private int _player1Score;
    private int _player2Score;
    
    private float _normalizedDifficulty;
    private float _currentSpawnInterval;
    private int _qteToSpawn;
    private float _currentChainTimer;

    private bool _spawnQTESeries;
    private bool _qtePhaseStarted;
    private bool _gameStarted;
    private float _timeSinceStart;

    void OnEnable()
    {
        OnKeybindPressed += CheckQTEInteraction;
        ActionsBus.OnGameBegin += LaunchGame;
    }

    void OnDisable()
    {
        OnKeybindPressed -= CheckQTEInteraction;
        ActionsBus.OnGameBegin -= LaunchGame;
    }

    private void LaunchGame()
    {
        _gameStarted = true;
        _playersAnimator.SetTrigger("StartGame");
    }

    private void Update()
    {
        if (!_gameStarted) return;
        
        // Calculate normalized difficulty
        _timeSinceStart = Mathf.Clamp(_timeSinceStart + Time.deltaTime, 0, _difficultyOverTime.keys[^1].time);

        if (!_qtePhaseStarted)
        {
            _playersAnimator.SetBool("Attack", false);
            return;
        }
        
        // If every QTE has been done, it's evaluation time!!
        if (spawnedQTE.Count == 0 && _qteToSpawn <= 0) EvaluateSeries();
        
        if (!_spawnQTESeries) return;
        
        // If no QTE to spawn left, stop series
        if (_qteToSpawn <= 0) StopQTESeries();
        
        _currentChainTimer += Time.deltaTime;
        if (_currentChainTimer >= _currentSpawnInterval)
        {
            SpawnQTE(true);
            SpawnQTE(false);
            _currentChainTimer = 0;
            _qteToSpawn--;
        }
    }

    private void EvaluateSeries()
    {
        _playersAnimator.SetBool("Attack", true);
        
        _qtePhaseStarted = false;
    }

    private void StartQTESeries()
    {
        _normalizedDifficulty = _difficultyOverTime.Evaluate(_timeSinceStart);
        _currentSpawnInterval = _spawnInterval.Evaluate(_normalizedDifficulty);
        _qteToSpawn = Mathf.RoundToInt(_chainAmount.Evaluate(_normalizedDifficulty));
        
        _spawnQTESeries = true;
        _qtePhaseStarted = true;
        _currentChainTimer = 0;

        _player1Score = 0;
        _player2Score = 0;
    }

    private void StopQTESeries()
    {
        _spawnQTESeries = false;
    }

    private void CheckQTEInteraction(int keybindIndex, bool player1)
    {
        if (!_gameStarted || !_qtePhaseStarted) return;
        
        foreach (QTE qte in spawnedQTE)
        {
            if (qte.data.keybindIndex != keybindIndex) continue;
            
            // Check that device is correct
            if (player1 && StaticPlayerData.Instance.p1UseGamepad != qte.data.useGamepad) continue;
            if (!player1 && StaticPlayerData.Instance.p2UseGamepad != qte.data.useGamepad) continue;
                
            int score = qte.Evaluate();
            if (score <= 0) continue;
                
            if (player1 && qte.isPlayer1) _player1Score += score;
            else if (!player1 && !qte.isPlayer1) _player2Score += score;
            else continue;
            break;
        }
        
    }

    private void SpawnQTE(bool player1)
    {
        bool gamepad = player1 && StaticPlayerData.Instance.p1UseGamepad || !player1 && StaticPlayerData.Instance.p2UseGamepad;
        
        // Get random QTE data
        int rnd = Random.Range(0, gamepad ? _qteGamepadDatas.Count : _qteKeyboardDatas.Count);
        QTEData data = gamepad ? _qteGamepadDatas[rnd] : _qteKeyboardDatas[rnd];

        // Randomize spawn pos
        Vector2 spawnPos;
        if (player1) spawnPos = _qtePlayer1SpawnAreas[Random.Range(0, _qtePlayer1SpawnAreas.Count)].position; 
        else spawnPos = _qtePlayer2SpawnAreas[Random.Range(0, _qtePlayer2SpawnAreas.Count)].position;
        Vector2 offset = new(Random.Range(-.5f, .5f), Random.Range(-.5f, .5f));
        spawnPos += offset;
        
        GameObject qteGo = Instantiate(_qtePrefab, spawnPos, Quaternion.identity);
        qteGo.name = "QTE" + _qteToSpawn;
        QTE qte = qteGo.transform.GetChild(0).GetComponent<QTE>();
        
        qte.data = data;
        qte.RingData.useGamepad = data.useGamepad;
        
        qte.perfTextSpawnPoint = _perfTextSpawnPoints[(player1 ? 0 : 1)];
        qte.Target.GetComponent<SpriteRenderer>().sprite = _targetSprites[gamepad ? 0 : 1];
        qte.Ring.GetComponent<SpriteRenderer>().sprite = _ringSprites[gamepad ? 0 : 1];
        
        // Change data accordingly
        qte.SetSortingOrder(_qteToSpawn);
        char deviceFirstLetter = player1 ? (StaticPlayerData.Instance.p1UseGamepad ? 'G' : 'K') : (StaticPlayerData.Instance.p2UseGamepad ? 'G' : 'K');
        qte.Animator.SetTrigger(deviceFirstLetter + "_QTE" + (qte.data.keybindIndex + 1));
        
        qte.isPlayer1 = player1;
        
        spawnedQTE.Add(qte);
    }
}