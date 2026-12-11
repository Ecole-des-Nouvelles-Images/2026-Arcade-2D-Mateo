using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlugAndPlayController : MonoBehaviour
{
    
    
    private void OnEnable()
    {
        InputSystem.onDeviceChange += OnDeviceChange;
    }

    private void OnDisable()
    {
        InputSystem.onDeviceChange -= OnDeviceChange;
    }

    private void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        if (change == InputDeviceChange.Added)
        {
            if (device is Gamepad)
            {
                Debug.Log("Gamepad detected");
            }
            else if (device is Keyboard)
            {
                Debug.Log("Keyboard detected");
            }
        }

        if (change == InputDeviceChange.Removed)
        {
            if (device is Gamepad)
            {
                Debug.Log("Gamepad Removed");
            }
            else if (device is Keyboard)
            {
                Debug.Log("Keyboard Removed"); 
            }
        }
    }
}
