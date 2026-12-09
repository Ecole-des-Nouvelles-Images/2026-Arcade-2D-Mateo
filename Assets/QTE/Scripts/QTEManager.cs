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

    [Header("References")] 
    [SerializeField] private Animator _playersAnimator;
    [SerializeField] private GameObject _qtePrefab;
    [SerializeField] private List<QTEData> _qteDatas;
    [SerializeField] private List<Transform> _qteSpawnAreas;

    public static List<QTE> spawnedQTE = new();

    public static Action<int> OnKeybindPressed;
    
    private float _normalizedDifficulty;
    private float _currentSpawnInterval;
    private int _qteToSpawn;
    private float _currentChainTimer;

    private bool _spawnQTESeries;
    private bool _qtePhaseStarted;
    private float _timeSinceStart;

    void OnEnable()
    {
        OnKeybindPressed += CheckQTEInteraction;
    }

    void OnDisable()
    {
        OnKeybindPressed -= CheckQTEInteraction;
    }

    private void Update()
    {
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
            SpawnQTE();
            _currentChainTimer = 0;
            _qteToSpawn--;
        }
    }

    private void EvaluateSeries()
    {
        Debug.Log("finished all QTEs, time to evaluate everything");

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
    }

    private void StopQTESeries()
    {
        _spawnQTESeries = false;
    }

    private void CheckQTEInteraction(int keybindIndex)
    {
        foreach (QTE qte in spawnedQTE)
        {
            if (qte.data.keybindIndex == keybindIndex)
            {
                qte.Evaluate();
                break;
            }
        }
    }

    private void SpawnQTE()
    {
        Vector2 spawnPos = _qteSpawnAreas[Random.Range(0, _qteSpawnAreas.Count)].position;
        Vector2 offset = new(Random.Range(-.5f, .5f), Random.Range(-.5f, .5f));
        spawnPos += offset;
        
        GameObject qteGo = Instantiate(_qtePrefab, spawnPos, Quaternion.identity);
        QTE qte = qteGo.GetComponent<QTE>();
        
        // Assign random QTE data
        int rnd = Random.Range(0, _qteDatas.Count);
        QTEData data = _qteDatas[rnd];
        qte.data = data;
        
        // Change data accordingly
        qte.SpriteRenderer.sprite = data.sprite;
        qte.SpriteRenderer.sortingOrder = _qteToSpawn;
        qte.Animator.runtimeAnimatorController = data.animOverride;
        
        spawnedQTE.Add(qteGo.GetComponent<QTE>());
    }
}