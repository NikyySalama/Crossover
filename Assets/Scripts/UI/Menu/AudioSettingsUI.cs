using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private Slider musicSlider;

    [SerializeField]
    private Slider sfxSlider;

    #endregion


    #region Unity Methods

    private void Start()
    {
        InitializeSliders();
        SubscribeEvents();
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }

    #endregion


    #region Initialization

    private void InitializeSliders()
    {
        if (AudioManager.Instance == null)
        {
            return;
        }

        musicSlider.SetValueWithoutNotify(
            AudioManager.Instance.MusicVolume
        );

        sfxSlider.SetValueWithoutNotify(
            AudioManager.Instance.SFXVolume
        );
    }

    #endregion


    #region Subscriptions

    private void SubscribeEvents()
    {
        musicSlider.onValueChanged.AddListener(
            OnMusicVolumeChanged
        );

        sfxSlider.onValueChanged.AddListener(
            OnSFXVolumeChanged
        );
    }

    private void UnsubscribeEvents()
    {
        musicSlider.onValueChanged.RemoveListener(
            OnMusicVolumeChanged
        );

        sfxSlider.onValueChanged.RemoveListener(
            OnSFXVolumeChanged
        );
    }

    #endregion


    #region Listeners

    private void OnMusicVolumeChanged(float volume)
    {
        AudioManager.Instance?.SetMusicVolume(volume);
    }

    private void OnSFXVolumeChanged(float volume)
    {
        AudioManager.Instance?.SetSFXVolume(volume);
    }

    #endregion
}
