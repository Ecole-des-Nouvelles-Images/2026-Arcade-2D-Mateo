using UnityEngine;

public class StaticPlayerData : MonoBehaviour
{
    public static StaticPlayerData Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
    }
}
