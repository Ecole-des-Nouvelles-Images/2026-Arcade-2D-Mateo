using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class QTEInputController : MonoBehaviour
{
      public void OnAction1(InputAction.CallbackContext ctxt)
      {
          if (ctxt.performed) QTEManager.OnKeybindPressed(0);
      }      
      
      public void OnAction2(InputAction.CallbackContext ctxt)
      {
          if (ctxt.performed) QTEManager.OnKeybindPressed(1);
      }      
      
      public void OnAction3(InputAction.CallbackContext ctxt)
      {
          if (ctxt.performed) QTEManager.OnKeybindPressed(2);
      }
      
      // TODO: all 12 actions (crashout)
}