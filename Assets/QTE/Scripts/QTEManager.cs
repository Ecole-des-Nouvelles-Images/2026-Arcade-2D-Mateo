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
    [SerializeField] private GameObject _qtePrefab;
    [SerializeField] private List<QTEData> _qteDatas;

    public static List<QTE> spawnedQTE = new();

    public static Action<int> OnKeybindPressed;
    
    private float _normalizedDifficulty;
    private float _currentSpawnInterval;
    private float _qteToSpawn;
    private float _currentChainTimer;

    private bool _spawnQTESeries;
    private float _timeSinceStart;

    void OnEnable()
    {
        OnKeybindPressed += CheckQTEInteraction;
    }

    void OnDisable()
    {
        OnKeybindPressed -= CheckQTEInteraction;
    }

    private void Start()
    {
        SpawnQTE();
    }

    private void Update()
    {
        // Calculate normalized difficulty
        _timeSinceStart = Mathf.Clamp(_timeSinceStart + Time.deltaTime, 0, _difficultyOverTime.keys[^1].time);
        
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

    private void StartQTESeries()
    {
        _normalizedDifficulty = _difficultyOverTime.Evaluate(_timeSinceStart);
        _currentSpawnInterval = _spawnInterval.Evaluate(_normalizedDifficulty);
        _qteToSpawn = _chainAmount.Evaluate(_normalizedDifficulty);
        
        _spawnQTESeries = true;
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
        GameObject qteGo = Instantiate(_qtePrefab, transform.position, Quaternion.identity);
        QTE qte = qteGo.GetComponent<QTE>();
        
        // Assign random QTE data
        int rnd = Random.Range(0, _qteDatas.Count);
        QTEData data = _qteDatas[rnd];
        qte.data = data;
        
        // Change data accordingly
        qte.SpriteRenderer.sprite = data.sprite;
        qte.Animator.runtimeAnimatorController = data.animOverride;
        
        spawnedQTE.Add(qteGo.GetComponent<QTE>());
    }
}