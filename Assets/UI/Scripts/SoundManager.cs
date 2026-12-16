using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioMixer _audioMixer;
    
    [SerializeField] private Slider _musicVolume;
    [SerializeField] private Slider _generalVolume;
    [SerializeField] private Slider _effectVolume;

    private void Start()
    {
        SetMusicVolume();
        SetGeneralVolume();
        SetEffectVolume();
    }
    public void SetMusicVolume()
    {
        float Musicvolume = _musicVolume.value;
        _audioMixer.SetFloat("Music", Mathf.Log10(Musicvolume) * 20);
    }

    public void SetGeneralVolume()
    {
        float generalVolume = _generalVolume.value;
        _audioMixer.SetFloat("General",  Mathf.Log10(generalVolume) * 20);
    }
    public void SetEffectVolume()
    {
        float effectVolume = _effectVolume.value;
        _audioMixer.SetFloat("Effect", Mathf.Log10(effectVolume) * 20);
    }
}
