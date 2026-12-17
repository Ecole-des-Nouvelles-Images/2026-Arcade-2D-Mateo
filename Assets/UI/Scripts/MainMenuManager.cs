using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
using UnityEngine.UI;
using Button = UnityEngine.UIElements.Button;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private GameObject _optionPanel;
    [SerializeField] private GameObject _creditsPanel;
    [SerializeField] private GameObject _arrowsMenu;
    
    [SerializeField] private GameObject _optionFirstButton;
    [SerializeField] private GameObject _creditsFirstButton;
    [SerializeField] private GameObject _firstButton;
    [SerializeField] private GameObject _lastButtonUsed;

    [SerializeField] private GameObject _environnement1;
    [SerializeField] private GameObject _environnement2;
    [SerializeField] private GameObject _environnement3;
    [SerializeField] private int _currentEnvironnement = 0;

    [SerializeField] private GameObject _healthSystem;
    
    PlugAndPlayController _plugAndPlayController;
     private bool startButtonPressed = false;
    
    
    public void Start()
    {
        _plugAndPlayController = GetComponent<PlugAndPlayController>();
        _mainMenuPanel.SetActive(true);
        _optionPanel.SetActive(false);
        _creditsPanel.SetActive(false);
        _arrowsMenu.SetActive(true);
        _environnement1.SetActive(true);
        _environnement2.SetActive(false);
        _environnement3.SetActive(false);
        _healthSystem.SetActive(false);
    }

    private void Update()
    {
        if (_plugAndPlayController.inputCount == 2 && startButtonPressed)
        {
            StartGame();
        }
        else if (_plugAndPlayController.inputCount < 2 &&  startButtonPressed)
        {
            Debug.Log("Need 2 Rivals for launch"); 
            startButtonPressed = false;
        }
        
    }

    public void OnNavigate(InputValue value) {
       Vector2 input =  value.Get<Vector2>() ;

        if (_optionPanel.activeSelf || _creditsPanel.activeSelf || !_mainMenuPanel.activeSelf)
        {
           return;
        }
       
        if (input.x < -0.1f)
        {
            _currentEnvironnement = (_currentEnvironnement + 1) % 3;
        }
        else if (input.x > 0.1f)
        {
            _currentEnvironnement =  (_currentEnvironnement + 2) % 3;
        }
        else
        {
            return;
        }
        
        _environnement1.SetActive(_currentEnvironnement == 0);
        _environnement2.SetActive(_currentEnvironnement == 1);
        _environnement3.SetActive(_currentEnvironnement == 2);
        
    }
    public void StartGame()
    {
        _mainMenuPanel.SetActive(false);
        _optionPanel.SetActive(false);
        _creditsPanel.SetActive(false);
        _arrowsMenu.SetActive(false);
        _environnement1.SetActive(true);
        _environnement2.SetActive(false);
        _environnement3.SetActive(false);
        _healthSystem.SetActive(true);
        
        ActionsBus.OnGameBegin();
    }
    
    public void OpenCredits()
    {
        _lastButtonUsed = EventSystem.current.currentSelectedGameObject;
        
        Debug.Log("opening credits menu");
        
        _creditsPanel.SetActive(true);
        _mainMenuPanel.SetActive(false);
        _optionPanel.SetActive(false);
        
        EventSystem.current.SetSelectedGameObject(_creditsFirstButton.gameObject);
    }

    public void OpenOption()
    {
        _lastButtonUsed = EventSystem.current.currentSelectedGameObject;
        
        _optionPanel.SetActive(true);
        _creditsPanel.SetActive(false);
        _mainMenuPanel.SetActive(false);
        
        EventSystem.current.SetSelectedGameObject(_optionFirstButton.gameObject);
       // _optionFirstButton.Select();
    }
    
    public void GoBackToMainMenu()
    {
        _mainMenuPanel.SetActive(true);
        _optionPanel.SetActive(false);
        _creditsPanel.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_lastButtonUsed.gameObject);
        
    }
    public void Exit(){
        Application.Quit();
    }

    public void StartButtonPressed()
    {
        startButtonPressed = true;
    }
}


