using UnityEngine;using UnityEngine.InputSystem;

public class StaticPlayerData : MonoBehaviour
{
    public static StaticPlayerData Instance;
    
    // Player 1
    [HideInInspector] public bool isP1Connected;
    [HideInInspector] public bool p1UseGamepad;
    
    // Player 2
    [HideInInspector] public bool isP2Connected;
    [HideInInspector] public bool p2UseGamepad;

    private void Awake()
    {
        Debug.Log("awake");
        if (Instance != null && Instance != this) Destroy(this);
        Instance = this;
        
        
    }
}