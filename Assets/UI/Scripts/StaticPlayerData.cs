using UnityEngine;using UnityEngine.InputSystem;

public class StaticPlayerData : MonoBehaviour
{
    public static StaticPlayerData Instance;
    
    // Player 1
    [HideInInspector] public InputDevice player1Device;
    
    // Player 2
    [HideInInspector] public InputDevice player2Device;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        Instance = this;
        
        
    }
}