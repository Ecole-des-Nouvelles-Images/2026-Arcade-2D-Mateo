using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class QTEInputController : MonoBehaviour
{
    private bool IsPlayer1(InputAction.CallbackContext ctxt)
    {
        // Debug.Log("id: " + ctxt.control.device.deviceId + "; player 1: " + StaticPlayerData.Instance.player1Device.deviceId);
        //Debug.Log(StaticPlayerData.Instance.player1Device.description.deviceClass);
        
        // return ctxt.control.device.deviceId == StaticPlayerData.Instance.player1Device.deviceId;
        return true;
    }
    
      public void OnAction1(InputAction.CallbackContext ctxt)
      {
          if (ctxt.performed) QTEManager.OnKeybindPressed(0, IsPlayer1(ctxt));
      }      
      
      public void OnAction2(InputAction.CallbackContext ctxt)
      {
          if (ctxt.performed) QTEManager.OnKeybindPressed(1, IsPlayer1(ctxt));
      }      
      
      public void OnAction3(InputAction.CallbackContext ctxt)
      {
          if (ctxt.performed) QTEManager.OnKeybindPressed(2, IsPlayer1(ctxt));
      }

      public void OnAction4(InputAction.CallbackContext ctxt)
      {
          if (ctxt.performed) QTEManager.OnKeybindPressed(3, IsPlayer1(ctxt));
      }
      
      // TODO: all 12 actions (crashout)
}