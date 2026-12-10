using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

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
        // DOTween.Sequence().Append(transform.DOScale(Vector2.one * .1f, 5)).SetEase(Ease.InSine).OnComplete(Miss);
    }

    private void OnDestroy()
    {
        QTEManager.spawnedQTE.Remove(this);
    }

    private void FixedUpdate()
    {
        if (!_hasRingSpawned) return;

        _frameCount++;
        // Debug.Log($"qte n°{SpriteRenderer.sortingOrder}: frame {_frameCount}");
    }

    private void OnStartAnimFinished() => _hasRingSpawned = true;

    public int Evaluate()
    {
        // Clicked too early, don't execute QTE
        if (!_hasRingSpawned) return - 1;
        
        ExecuteTween();
        
        FrameTimings[] timings = Enum.GetValues(typeof(FrameTimings)).Cast<FrameTimings>().Reverse().ToArray();
        for (int i = 0; i < timings.Length; i++)
        {
            FrameTimings timing = timings[i];
            _frameCount -= (int)timing;
            if (_frameCount > 0) continue;
            
            return _timingPoints[i];
        }
        
        Debug.LogError("Error evaluating QTE, somehow frame count was higher than sum of timings??? current frame count is " + _frameCount);
        return -1;
    }

    void Miss()
    {
        _hasRingSpawned = false;
        
        transform.parent.DOMoveY(transform.position.y - 1f, .6f).SetEase(Ease.Linear);
        transform.DOShakePosition(.6f, new Vector3(1, 1, 0) * .08f, 40, 90).SetEase(Ease.Linear);
        transform.GetComponent<SpriteRenderer>().DOFade(0, .6f);
        
        Destroy(gameObject ,.6f);
    }

    void ExecuteTween()
    {
        _hasRingSpawned = false;
        
        // Freeze anim
        GetComponent<Animator>().speed = 0;
        
        float randX = Random.Range(-1f, 1f);

        transform.DOMoveX(transform.position.x + randX, .6f).SetEase(Ease.Linear);
        transform.GetComponent<SpriteRenderer>().DOFade(0, .6f);
        transform.DORotate(transform.localEulerAngles + ((randX >= 0) ? Vector3.forward * 180 : Vector3.back * 180), .6f).SetEase(Ease.Linear);

        Rigidbody2D rb = gameObject.GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.AddForce(Vector2.up * 3, ForceMode2D.Impulse);
        
        Destroy(gameObject, .6f);
    }
}