using System.Collections.Generic;
using UnityEngine;

public class QTERingData : MonoBehaviour
{
    [HideInInspector] public bool useGamepad;
    [SerializeField] private List<CircleCollider2D> _gamepadPerfColliders;
    [SerializeField] private List<BoxCollider2D> _keyboardPerfColliders;
    
    private CircleCollider2D _ringCircleCollider;
    private BoxCollider2D _ringBoxCollider;
    
    public int CollisionCount
    {
        get
        {
            int count = 0;
            if (useGamepad)
            {
                foreach (CircleCollider2D circle in _gamepadPerfColliders)
                {
                    if (_ringCircleCollider.radius * transform.localScale.x <= circle.radius) count++;
                }
                return count;
            }

            foreach (BoxCollider2D box in _keyboardPerfColliders)
            {
                if (_ringBoxCollider.bounds.size.x * transform.localScale.x <= box.bounds.size.x) count++;
            }
            return count;
        }
    }

    private void Awake()
    {
        _ringCircleCollider = GetComponent<CircleCollider2D>();
        _ringBoxCollider = GetComponent<BoxCollider2D>();

        _ringCircleCollider.enabled = useGamepad;
        _ringBoxCollider.enabled = !useGamepad;
    }
}
