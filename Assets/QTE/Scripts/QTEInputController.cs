using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class QTEInputController : MonoBehaviour
{
      public bool isP1;
    
      public void OnAction1(InputAction.CallbackContext ctxt)
      {
          if (ctxt.performed) QTEManager.OnKeybindPressed(0, isP1);
      }      
      
      public void OnAction2(InputAction.CallbackContext ctxt)
      {
          if (ctxt.performed) QTEManager.OnKeybindPressed(1, isP1);
      }      
      
      public void OnAction3(InputAction.CallbackContext ctxt)
      {
          if (ctxt.performed) QTEManager.OnKeybindPressed(2, isP1);
      }

      public void OnAction4(InputAction.CallbackContext ctxt)
      {
          Debug.Log("m performed");
          if (ctxt.performed) QTEManager.OnKeybindPressed(3, isP1);
      }
      
      // TODO: all 12 actions (crashout)
}