using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlugAndPlayController : MonoBehaviour
{ 
  
  public float _inputCount;
  
  private bool _gamepadDetected = false;
  private bool _keyboardDetected = false;  
  
  
  private void OnEnable()
  {
    InputSystem.onDeviceChange += OnDeviceChange;
    
  }

  private void OnDisable()
  {
    InputSystem.onDeviceChange -= OnDeviceChange;
   
  }
  private void Update()
  {
    if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame && !_keyboardDetected)
    {
      _keyboardDetected = true;
      Debug.Log("Keyboard Connected");
      _inputCount++;
    }
    
    if(Gamepad.current != null && Gamepad.current.wasUpdatedThisFrame && !_gamepadDetected)
    {
      _gamepadDetected = true;
      Debug.Log("Gamepad Connected");
      _inputCount++;
    }
  }

  private void OnDeviceChange(InputDevice device, InputDeviceChange change)
  {
    if (device is Gamepad && change == InputDeviceChange.Disconnected)
    {
      _gamepadDetected = false;
      Debug.Log("Gamepad Disconnected");
      _inputCount--;
    }

    if (device is Keyboard && change == InputDeviceChange.Disconnected)
    {
      _keyboardDetected = false;
      Debug.Log("Keyboard Disconnected");
      _inputCount--;
    }
  }
  
}
