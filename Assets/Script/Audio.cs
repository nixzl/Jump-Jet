using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    [Header("UI Volume Sliders")]
    [SerializeField] Slider masterSlider;
    [SerializeField] Slider bgmSlider;
    [SerializeField] Slider sfxSlider;

    [Header("Audio Clips")]
    public AudioClip BGM;
    public AudioClip Jump;
    public AudioClip BoostJump;
    public AudioClip BreakRock;
    public AudioClip HitObstacle;

    private const string MasterVolumeKey = "MasterVolume";
    private const string BGMVolumeKey = "BGMVolume";
    private const string SFXVolumeKey = "SFXVolume";

    private float masterVolume = 1f;
    private float bgmVolume = 1f;
    private float sfxVolume = 1f;

    private void Start()
    {
        // Load saved volumes (defaults to 1 = full volume)
        masterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MasterVolumeKey, 1f));
        bgmVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(BGMVolumeKey, 1f));
        sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SFXVolumeKey, 1f));

        ApplyVolume();

        SetupSlider(masterSlider, masterVolume, SetMasterVolume);
        SetupSlider(bgmSlider, bgmVolume, SetBGMVolume);
        SetupSlider(sfxSlider, sfxVolume, SetSFXVolume);

        if (musicSource != null && BGM != null)
        {
            musicSource.clip = BGM;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    private void SetupSlider(Slider slider, float initialValue, UnityAction<float> callback)
    {
        if (slider == null) return;

        slider.wholeNumbers = false;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.SetValueWithoutNotify(initialValue);
        slider.onValueChanged.AddListener(callback);
    }

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        ApplyVolume();
        PlayerPrefs.SetFloat(MasterVolumeKey, masterVolume);
    }

    public void SetBGMVolume(float value)
    {
        bgmVolume = Mathf.Clamp01(value);
        ApplyVolume();
        PlayerPrefs.SetFloat(BGMVolumeKey, bgmVolume);
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        ApplyVolume();
        PlayerPrefs.SetFloat(SFXVolumeKey, sfxVolume);
    }

    private void ApplyVolume()
    {
        if (musicSource != null)
            musicSource.volume = masterVolume * bgmVolume;

        if (SFXSource != null)
            SFXSource.volume = masterVolume * sfxVolume;
    }

    private void OnDestroy()
    {
        if (masterSlider != null)
            masterSlider.onValueChanged.RemoveListener(SetMasterVolume);

        if (bgmSlider != null)
            bgmSlider.onValueChanged.RemoveListener(SetBGMVolume);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.RemoveListener(SetSFXVolume);

        PlayerPrefs.Save();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (SFXSource == null) return;
        AudioClip toPlay = clip != null ? clip : Jump;
        if (toPlay != null)
        {
            SFXSource.PlayOneShot(toPlay);
        }
    }

    public void PlayJump()
    {
        PlaySFX(Jump);
    }

    public void PlayBoost()
    {
        PlaySFX(BoostJump != null ? BoostJump : Jump);
    }

    public void PlayBreak()
    {
        if (SFXSource != null && BreakRock != null)
        {
            SFXSource.PlayOneShot(BreakRock);
        }
    }

    public void PlayHit()
    {
        if (SFXSource != null && HitObstacle != null)
        {
            SFXSource.PlayOneShot(HitObstacle);
        }
    }
}