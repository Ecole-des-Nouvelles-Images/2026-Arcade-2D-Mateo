using System;
using DG.Tweening;
using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlugAndPlayController : MonoBehaviour
{
  [Header("Control scheme logos")] 
  [SerializeField] private Image _p1Scheme;
  [SerializeField] private Image _p2Scheme;
  [SerializeField] private Sprite _keyboardLogo;
  [SerializeField] private Sprite _gamepadLogo;
  
  public int inputCount;
  private bool _addPlayerNextFrame;

  public void AddPlayerNextFrame(PlayerInput input)
  {
    if (StaticPlayerData.Instance != null) AddPlayer(input);
    else DOTween.Sequence().AppendInterval(0.01f).OnComplete(() => AddPlayer(input));
  }

  public void AddPlayer(PlayerInput input)
  {
    inputCount++;
    
    // 2nd player added
    if (inputCount == 2)
    {
      StaticPlayerData.Instance.isP2Connected = true;
      StaticPlayerData.Instance.p2UseGamepad = input.currentControlScheme == "Gamepad";
      input.GetComponent<QTEInputController>().isP1 = false;
      

      _p2Scheme.sprite = StaticPlayerData.Instance.p2UseGamepad ? _gamepadLogo : _keyboardLogo;
      _p2Scheme.enabled = true;
    }

    // First player added
    else
    {
      StaticPlayerData.Instance.isP1Connected = true;
      StaticPlayerData.Instance.p1UseGamepad = input.currentControlScheme == "Gamepad";
      
      _p1Scheme.sprite = StaticPlayerData.Instance.p1UseGamepad ? _gamepadLogo : _keyboardLogo;
      _p1Scheme.enabled = true;
    }
  }

  public void RemovePlayer(PlayerInput input)
  {
    Debug.Log("removed player");
    
    // 2nd player disconnected
    if (inputCount == 2)
    {
      StaticPlayerData.Instance.isP2Connected = false;
      _p2Scheme.enabled = false;
    }
    
    // 1st player disconnected
    else
    {
      StaticPlayerData.Instance.isP1Connected = false;      
      _p1Scheme.enabled = false;
    }
    inputCount--;
  }
}