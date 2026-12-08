using DG.Tweening;
using UnityEngine;

public class QTE : MonoBehaviour
{
    public QTEData data;
    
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
        DOTween.Sequence().Append(transform.DOScale(Vector2.one * .1f, 5)).SetEase(Ease.InSine)
            .OnComplete(() => Destroy(gameObject));
    }

    private void OnDestroy()
    {
        QTEManager.spawnedQTE.Remove(this);
    }

    public int Evaluate()
    {
        // TODO: QTE evaluation
        
        Debug.Log("performed QTE!!!");
        Destroy(gameObject);
        return 0;
    }
}