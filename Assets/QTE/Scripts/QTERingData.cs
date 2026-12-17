using System.Collections.Generic;
using UnityEngine;

public class QTERingData : MonoBehaviour
{
    [SerializeField] private List<Collider2D> _perfColliders;
    
    public int CollisionCount { get; private set; }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"other parent: {other.transform.parent}, own parent: {transform.parent}, equality: {other.transform.parent == transform.parent}");
        if (other.transform.parent != transform.parent) return;
        Debug.Log("collision!!!");

        CollisionCount++;
    }
}
