using System;
using UnityEngine;

public class PlayerHealthController : MonoBehaviour
{
    [SerializeField] private float _maxHealth;
    private float _currentHealth;
    
    private void OnEnable()
    {
        ActionsBus.OnPlayerAttack += CheckForDamage;
    }

    private void OnDisable()
    {
        ActionsBus.OnPlayerAttack -= CheckForDamage;
    }

    private void CheckForDamage(GameObject attacker)
    {
        if (attacker != gameObject) TakeDamage();
    }
    
    private void TakeDamage()
    {
        // When the player that has holds this script takes damage
        Debug.Log($"player {gameObject.name} got hit by opponent!!");
    }
}
