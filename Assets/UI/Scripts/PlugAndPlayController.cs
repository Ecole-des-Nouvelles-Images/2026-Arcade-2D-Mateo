using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlugAndPlayController : MonoBehaviour
{ 
  [Header("P1")]
  [SerializeField] private GameObject _gamepadLogoP1;
  [SerializeField] private GameObject _keyboardLogoP1;
  
  [Header("P2")]
  [SerializeField] private GameObject _gamepadLogoP2;
  [SerializeField] private GameObject _keyboardLogoP2;
  
  public float _inputCount;
  
  // public bool _gamepadDetected = false;
  // public bool _keyboardDetected = false;
  
  // private InputDevice _inputDeviceP1;
  // private InputDevice _inputDeviceP2;
  

  private void Start()
  {
    _gamepadLogoP1.SetActive(false);
    _keyboardLogoP1.SetActive(false);
    _gamepadLogoP2.SetActive(false);
    _keyboardLogoP2.SetActive(false);
    
    foreach (InputDevice device in GetComponent<PlayerInput>().devices)
    {
      Debug.Log(device.description.deviceClass);
    }
  }

  private void OnEnable()
  {
    InputSystem.onDeviceChange += OnDeviceChange;
    //RefreshingAssignement();
  }

  private void OnDisable()
  {
    InputSystem.onDeviceChange -= OnDeviceChange;
  }

  // public void AddPlayer(PlayerInput input)
  // {
  //   Debug.Log("added player " + input.gameObject.name);
  // }
  
  private void Update()
  {
    // if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame && !_keyboardDetected)
    // {
    //
    // }
    //
    // if(Gamepad.current != null && Gamepad.current.wasUpdatedThisFrame && !_gamepadDetected)
    // {
    //
    // }
  }

  private void OnDeviceChange(InputDevice device, InputDeviceChange change)
  {
    switch (change)
    {
      case InputDeviceChange.Added:
        Debug.Log("Device added: " + device);
        break;
      case InputDeviceChange.Removed:
        Debug.Log("Device removed: " + device);
        break;
      case InputDeviceChange.ConfigurationChanged:
        Debug.Log("Device configuration changed: " + device);
        break;
    }

    return;
    
    Debug.Log($"change: {device}, {change}");
     /*if(change == InputDeviceChange.Added || 
        change == InputDeviceChange.Removed || 
        change == InputDeviceChange.Disconnected ||
        change == InputDeviceChange.Reconnected)
     {
       RefreshingAssignement();
     }*/
     
     if (device is Gamepad && change == InputDeviceChange.Added)
     {
       //_gamepadDetected = true;
       _gamepadLogoP1.SetActive(true);
       _keyboardLogoP1.SetActive(false);
       _gamepadLogoP2.SetActive(true);
       _keyboardLogoP2.SetActive(false);
       Debug.Log("Gamepad Connected");
       _inputCount++;
     }     
     
     if (device is Keyboard && change == InputDeviceChange.Added)
     {
       //_keyboardDetected = true;
       _keyboardLogoP1.SetActive(true);
       _gamepadLogoP2.SetActive(false);
       _keyboardLogoP2.SetActive(true);
       _gamepadLogoP2.SetActive(false);
       Debug.Log("Keyboard Connected");
       _inputCount++;
     }
     
    if (device is Gamepad && change == InputDeviceChange.Disconnected)
    {
      //_gamepadDetected = false;
      _gamepadLogoP1.SetActive(false);
      _gamepadLogoP2.SetActive(false);
      Debug.Log("Gamepad Disconnected");
      _inputCount--;
    }
    
    if (device is Keyboard && change == InputDeviceChange.Disconnected)
    {
      //_keyboardDetected = false;
      _keyboardLogoP1.SetActive(false);
      _keyboardLogoP2.SetActive(false);
      Debug.Log("Keyboard Disconnected");
      _inputCount--;
    }
  }

  
  
}
