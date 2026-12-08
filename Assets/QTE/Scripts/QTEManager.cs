using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class QTEManager : MonoBehaviour
{
    [SerializeField] private GameObject _qtePrefab;
    [SerializeField] private List<QTEData> _qteDatas;

    public static List<QTE> spawnedQTE = new();

    public static Action<int> OnKeybindPressed;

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

    private void CheckQTEInteraction(int keybindIndex)
    {
        Debug.Log("checking for performed QTE...");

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