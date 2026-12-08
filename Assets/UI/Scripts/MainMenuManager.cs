using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject optionPanel;
    [SerializeField] private GameObject creditsPanel;

    [SerializeField] private GameObject _environnement1;
    [SerializeField] private GameObject _environnement2;
    [SerializeField] private GameObject _environnement3;

    public void Start()
    {
        mainMenuPanel.SetActive(true);
        optionPanel.SetActive(false);
        creditsPanel.SetActive(false);
    }

   /* void Update()
    {
        OnNavigate(default);
    }

    public void OnNavigate(InputAction.CallbackContext ctxt)
    {
        ctxt.ReadValue<Vector2>();
    }*/
    public void StartGame()
    {
        mainMenuPanel.SetActive(false);
        optionPanel.SetActive(false);
        creditsPanel.SetActive(false);
    }
    
    public void OpenCredits()
    {
        creditsPanel.SetActive(true);
        mainMenuPanel.SetActive(false);
        optionPanel.SetActive(false);
    }

    public void OpenOption()
    {
        optionPanel.SetActive(true);
        creditsPanel.SetActive(false);
        mainMenuPanel.SetActive(false);
    }
    
    public void GoBackToMainMenu()
    {
        mainMenuPanel.SetActive(true);
        optionPanel.SetActive(false);
        creditsPanel.SetActive(false);
        
    }
    public void Exit(){
        Application.Quit();
    }
}


