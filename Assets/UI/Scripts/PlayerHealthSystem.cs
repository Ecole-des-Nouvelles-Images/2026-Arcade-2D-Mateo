using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealthSystem : MonoBehaviour
{
    [SerializeField] private Slider _healthBar;
    [SerializeField] private Slider _easeHealthBar;
    
    [SerializeField] private float _maxHealth;
    [SerializeField] private float _currentHealth;
    [SerializeField] private float _damage;
    [SerializeField] private float _lightDamage;
    [SerializeField] private float _lerpSpeed;
    [SerializeField] private float _healthBuff;

    private bool _isDead;
    
    [SerializeField] private float _deathWaitDuration;
    private float _deathWaitDurationTimer;
    
    MainMenuManager _manager;


    private void Start()
    {
        _currentHealth = _maxHealth;
    }

    private void Update()
    {
        if (_isDead)
        {
            _deathWaitDurationTimer += Time.deltaTime;
            if (_deathWaitDurationTimer >= _deathWaitDuration)
            {
                _isDead = false;
                RegainPosture();
            }
            return;
        }
        
        if (!_isDead && _currentHealth <= 0)
        {
            _isDead = true;
            _deathWaitDurationTimer = 0f;
        }
        
        if (_healthBar.value != _currentHealth)
        {
            _healthBar.value = _currentHealth;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            TakeDamage(_damage);
        }
        else if (Input.GetKeyDown(KeyCode.V))
        {
            TakeDamage(_lightDamage);
        }

        if (_healthBar.value != _easeHealthBar.value)
        {
            _easeHealthBar.value = Mathf.Lerp(_easeHealthBar.value, _currentHealth, _lerpSpeed);
        }
        
    }
    

    private void TakeDamage(float damage)
    {
        _currentHealth -= damage;
    }
    
    private void RegainPosture()
    {
        _currentHealth = _healthBuff;
        //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
}
