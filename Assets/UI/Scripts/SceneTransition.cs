
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTransition : MonoBehaviour
{
    [SerializeField] private Image _transitionImage;
    [SerializeField] private float _timeToFadeIn;
    [SerializeField] private float _timeTofadeOut;
    [SerializeField] private float _transitionTime;
    
    
    public PlayerHealthController _playerHealthController;

   
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            FadeAndLoad("LoganScene", _timeToFadeIn);
        }
    }
    public void FadeAndLoad(string sceneName, float duration)
    {
        StartCoroutine(FadeIn(sceneName, duration));
    }

    IEnumerator FadeIn(string sceneName, float duration)
    {
        float t = 0;
        Color c = _transitionImage.color;
        while (t < duration)
        {
            t+=  Time.deltaTime;
            c.a = t/duration; 
            _transitionImage.color = c;
            yield return null;
        }  
        StartCoroutine(StayInFade(sceneName, duration));
        //StartCoroutine(FadeOut( sceneName,  duration));
    }

    IEnumerator StayInFade(string sceneName, float duration)
    {
        float t = 0;
        Color c = _transitionImage.color;
        while (t < _transitionTime)
        {
            t+=  Time.deltaTime;
            c.a = 1f;
            yield return  null;
        }
        StartCoroutine(FadeOut( sceneName));
    }

    IEnumerator FadeOut(string sceneName)
    {
        float t = 0;
        Color c = _transitionImage.color;
        while (t < _timeTofadeOut)
        {
            t+=  Time.deltaTime;
            c.a = 1f - (t/_timeTofadeOut); 
            _transitionImage.color = c;
            yield return null;
        } 
        SceneManager.LoadScene(sceneName);
    }
   
}
