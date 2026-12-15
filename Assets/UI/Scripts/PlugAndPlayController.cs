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
  
  public bool _gamepadDetected = false;
  public bool _keyboardDetected = false;
  
  private InputDevice _inputDeviceP1;
  private InputDevice _inputDeviceP2;
  

  private void Start()
  {
    _gamepadLogoP1.SetActive(false);
    _keyboardLogoP1.SetActive(false);
    _gamepadLogoP2.SetActive(false);
    _keyboardLogoP2.SetActive(false);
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
  private void Update()
  {
    if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame && !_keyboardDetected)
    {
      _keyboardDetected = true;
      _keyboardLogoP1.SetActive(true);
      _gamepadLogoP2.SetActive(false);
      _keyboardLogoP2.SetActive(true);
      _gamepadLogoP2.SetActive(false);
      Debug.Log("Keyboard Connected");
      _inputCount++;
    }
    
    if(Gamepad.current != null && Gamepad.current.wasUpdatedThisFrame && !_gamepadDetected)
    {
      _gamepadDetected = true;
      _gamepadLogoP1.SetActive(true);
      _keyboardLogoP1.SetActive(false);
      _gamepadLogoP2.SetActive(true);
      _keyboardLogoP2.SetActive(false);
      Debug.Log("Gamepad Connected");
      _inputCount++;
    }
  }

  private void OnDeviceChange(InputDevice device, InputDeviceChange change)
  {
     /*if(change == InputDeviceChange.Added || 
        change == InputDeviceChange.Removed || 
        change == InputDeviceChange.Disconnected ||
        change == InputDeviceChange.Reconnected)
     {
       RefreshingAssignement();
     }*/
    if (device is Gamepad && change == InputDeviceChange.Disconnected)
    {
      _gamepadDetected = false;
      _gamepadLogoP1.SetActive(false);
      _gamepadLogoP2.SetActive(false);
      Debug.Log("Gamepad Disconnected");
      _inputCount--;
    }
    
    if (device is Keyboard && change == InputDeviceChange.Disconnected)
    {
      _keyboardDetected = false;
      _keyboardLogoP1.SetActive(false);
      _keyboardLogoP2.SetActive(false);
      Debug.Log("Keyboard Disconnected");
      _inputCount--;
    }
  }

  
  
}
