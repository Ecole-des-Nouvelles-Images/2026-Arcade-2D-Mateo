using System.Collections.Generic;
using UnityEngine;

public class QTERingData : MonoBehaviour
{
    [SerializeField] private List<CircleCollider2D> _perfColliders;
    private CircleCollider2D _ringCollider;
    
    public int CollisionCount
    {
        get
        {
            int count = 0;
            foreach (CircleCollider2D circle in _perfColliders)
            {
                if (_ringCollider.radius * transform.localScale.x <= circle.radius) count++;
            }

            return count;
        }
    }

    private void Awake()
    {
        _ringCollider = GetComponent<CircleCollider2D>();
    }
    
    // private void OnTriggerEnter2D(Collider2D other)
    // {
    //     Debug.Log($"other parent: {other.transform.parent.parent}, own parent: {transform.parent.parent}, equality: {other.transform.parent.parent == transform.parent.parent}");
    //     Debug.Break();
    //     if (other.transform.parent.parent != transform.parent.parent) return;
    //     Debug.Log("collision!!!");
    //
    //     CollisionCount++;
    // }
}
