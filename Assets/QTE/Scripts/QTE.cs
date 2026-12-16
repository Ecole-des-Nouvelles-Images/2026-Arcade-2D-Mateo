using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Random = UnityEngine.Random;

public class QTE : MonoBehaviour
{
    public QTEData data;
    public bool isPlayer1;
    [SerializeField] private int[] _timingPoints = new int[5];

    [Header("Ring and target")] 
    [SerializeField] private float _ringShrinkDuration;
    [SerializeField] private Transform _ring;
    [SerializeField] private float _targetSpawnDuration;
    [SerializeField] private Transform _target;
    
    [Header("Perf texts")]
    [SerializeField] private GameObject[] _perfTexts = new GameObject[5];
    [SerializeField] private Transform _perfParent;
    [HideInInspector] public List<Transform> perfTextSpawnPoints; 

    // private enum FrameTimings
    // {
    //     Bad = 30, 
    //     Good = 15, 
    //     Super = 10, 
    //     Excellent = 4,
    //     Perfect = 1
    // }

    private bool _hasRingSpawned;
    
    public SpriteRenderer SpriteRenderer { get; private set; }
    public Animator Animator { get; private set; }

    private void Awake()
    {
        SpriteRenderer = GetComponent<SpriteRenderer>();
        Animator = GetComponent<Animator>();

        // Spawn target
        _target.localScale = Vector2.zero;
        DOTween.Sequence().AppendInterval(.3f)
            .Append(_target.DOScale(Vector2.one, _targetSpawnDuration));
    }

    private void OnDestroy()
    {
        QTEManager.spawnedQTE.Remove(this);
    }

    private void SpawnRing()
    {
        _hasRingSpawned = true;
        _ring.gameObject.SetActive(true);
        _ring.localScale = Vector2.one;

        _ring.DOScale(Vector2.zero, _ringShrinkDuration);
    }

    public int Evaluate()
    {
        // Clicked too early, don't execute QTE
        if (!_hasRingSpawned) return - 1;
        
        ExecuteTween();

        // TODO: change evaluation from timing-based to zone-based
        // FrameTimings[] timings = Enum.GetValues(typeof(FrameTimings)).Cast<FrameTimings>().Reverse().ToArray();
        // for (int i = 0; i < timings.Length; i++)
        // {
        //     FrameTimings timing = timings[i];
        //     _frameCount -= (int)timing;
        //     if (_frameCount > 0) continue;
        //
        //     PerfTextTween(_perfTexts[i]);
        //     
        //     return _timingPoints[i];
        // }
        //
        // Debug.LogError("Error evaluating QTE, somehow frame count was higher than sum of timings??? current frame count is " + _frameCount);
        return -1;
    }

    public void SetSortingOrder(int value)
    {
        SpriteRenderer.sortingOrder += value * 3;
        _ring.GetComponent<SpriteRenderer>().sortingOrder += value * 3;
        _target.GetComponent<SpriteRenderer>().sortingOrder += value * 3;
    }

    void PerfTextTween(GameObject prefab)
    {
        GameObject perfTxt = Instantiate(prefab, perfTextSpawnPoints[0].position, Quaternion.identity, perfTextSpawnPoints[0]);
        RectTransform rt = perfTxt.GetComponent<RectTransform>();
        TextMeshProUGUI text = rt.GetComponent<TextMeshProUGUI>();

        // Move and rotate
        rt.localEulerAngles = new Vector3(0, 0, Random.Range(-1f, 1f) * 15);
        rt.DOAnchorPosY(rt.anchoredPosition.y + 130, .65f).SetEase(Ease.Linear);
        
        // Fade sequence
        Sequence s = DOTween.Sequence();
        text.color = new Color(text.color.r, text.color.b, text.color.b, 0);
        s.Append(text.DOFade(1, .15f));
        s.AppendInterval(.3f);
        s.Append(text.DOFade(0, .2f));
    }

    void Miss()
    {
        if (!_hasRingSpawned) return;
        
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