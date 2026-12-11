using System.Collections;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealthSystem : MonoBehaviour
{
    [Header("Health Bar")]
    [SerializeField] private Slider _postureBar;
    [SerializeField] private Slider _easePostureBar;
    [SerializeField] private float _maxPosture;
    [SerializeField] private float _currentPosture;
    [SerializeField] private float _lerpSpeed;
    
    [Header("Damage System")]
    [SerializeField] private float _damage;
    [SerializeField] private float _lightDamage;
    
    [Header("Posture System")]
    [SerializeField] private float _postureBuff;
    [SerializeField] private float _postureBuffSpeed;
   
    
    private bool _isDead;
    
    [SerializeField] private float _deathWaitDuration;
    private float _deathWaitDurationTimer;
    
    MainMenuManager _manager;


    private void Start()
    {
        _currentPosture = _maxPosture;
    }

    private void Update()
    {
        if (_isDead)
        {
            _deathWaitDurationTimer += Time.deltaTime;
            if (_deathWaitDurationTimer >= _deathWaitDuration)
            {
                _isDead = false;
                StartCoroutine(RegainPosture());
            }
            return;
        }
        
        if (!_isDead && _currentPosture <= 0)
        {
            _isDead = true;
            _deathWaitDurationTimer = 0f;
        }
        
        if (_postureBar.value != _currentPosture)
        {
            _postureBar.value = _currentPosture;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            TakeDamage(_damage);
        }
        else if (Input.GetKeyDown(KeyCode.V))
        {
            TakeDamage(_lightDamage);
        }

        if (_postureBar.value != _easePostureBar.value)
        {
            _easePostureBar.value = Mathf.Lerp(_easePostureBar.value, _currentPosture, _lerpSpeed);
            if (_postureBar.value <= 0)
            {
                _easePostureBar.value = 0;
            }
        }
        
    }
    

    private void TakeDamage(float damage)
    {
        _currentPosture -= damage;
    }
    
    private IEnumerator RegainPosture()
    {

        float _startHealth = _currentPosture;
        float _targetHealth = Mathf.Min(_startHealth + _postureBuff, _maxPosture);
        float _elapsedTime = 0f;

        while (_elapsedTime < _postureBuffSpeed)
        {
            _elapsedTime += Time.deltaTime;
            
            _currentPosture = Mathf.Lerp(_startHealth, _targetHealth, _elapsedTime/_postureBuffSpeed);
            
            _postureBar.value = _currentPosture;
            yield return null;
        }

        _currentPosture = _targetHealth;
        _postureBar.value = _currentPosture;
        //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
}
