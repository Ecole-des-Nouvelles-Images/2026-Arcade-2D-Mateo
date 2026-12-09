using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

public class QTE : MonoBehaviour
{
    public QTEData data;
    [SerializeField] private int[] _timingPoints = new int[5];

    private enum FrameTimings
    {
        Bad = 30, 
        Good = 15, 
        Super = 10, 
        Excellent = 4,
        Perfect = 1
    }

    private int _frameCount;
    private bool _hasRingSpawned;
    
    public SpriteRenderer SpriteRenderer { get; private set; }
    public Animator Animator { get; private set; }

    private void Awake()
    {
        SpriteRenderer = GetComponent<SpriteRenderer>();
        Animator = GetComponent<Animator>();
    }
    
    private void Start()
    {
        // For debug, to make sure QTE works
        DOTween.Sequence().Append(transform.DOScale(Vector2.one * .1f, 5)).SetEase(Ease.InSine).OnComplete(Miss);
    }

    private void OnDestroy()
    {
        QTEManager.spawnedQTE.Remove(this);
    }

    private void FixedUpdate()
    {
        if (!_hasRingSpawned) return;

        _frameCount++;
        Debug.Log($"qte n°{SpriteRenderer.sortingOrder}: frame {_frameCount}");
    }

    private void OnStartAnimFinished() => _hasRingSpawned = true;

    public int Evaluate()
    {
        // Clicked too early, don't execute QTE
        if (!_hasRingSpawned) return - 1;
        
        ExecuteTween();

        FrameTimings[] timings = Enum.GetValues(typeof(FrameTimings)).Cast<FrameTimings>().ToArray();
        for (int i = 0; i < timings.Length; i++)
        {
            FrameTimings timing = timings[i];
            _frameCount -= (int)timing;
            if (_frameCount > 0) continue;
            
            Debug.Log("executed qte with a rating of " + timing);
            return _timingPoints[i];
        }
        
        Debug.LogError("Error evaluating QTE, somehow frame count was higher than sum of timings??? current frame count is " + _frameCount);
        return -1;
    }

    void Miss()
    {
        Debug.Log("missed");
        Destroy(gameObject);
    }

    void ExecuteTween()
    {
        Destroy(gameObject);
    }
}