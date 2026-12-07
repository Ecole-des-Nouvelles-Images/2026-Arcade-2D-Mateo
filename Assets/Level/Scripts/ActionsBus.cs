using System;
using UnityEngine;

public static class ActionsBus
{
    public static Action OnPlayStart;
    public static Action OnGameBegin;

    public static Action<GameObject> OnPlayerDeath;
    public static Action OnGameEnd;
    
    public static Action<GameObject> OnPlayerAttack;
}
