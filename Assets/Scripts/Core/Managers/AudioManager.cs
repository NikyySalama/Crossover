using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    #region Singleton

    public static AudioManager Instance { get; private set; }

    #endregion


    #region Constants

    private const string MUSIC_VOLUME_PARAMETER = "MusicVolume";
    private const string SFX_VOLUME_PARAMETER = "SFXVolume";

    private const string MUSIC_VOLUME_PREF = "MusicVolume";
    private const string SFX_VOLUME_PREF = "SFXVolume";

    private const float MIN_NORMALIZED_VOLUME = 0.0001f;
    private const float GAME_MUSIC_FIRST_CLIP_PROGRESS = 0.5f;

    #endregion


    #region Properties

    [Header("Audio Sources")]
    [SerializeField]
    private AudioSource musicSource;

    [SerializeField]
    private AudioSource sfxSource;

    [SerializeField]
    private AudioMixer audioMixer;

    // Music
    private AudioClip menuMusic;
    private AudioClip gameMusic;
    private AudioClip gameOverMusic;

    public float MusicLoadingProgress { get; private set; }
    public bool IsGameMusicReady { get; private set; }

    [Header("Sound Effects")]
    [SerializeField]
    private AudioClip jumpSound;

    [SerializeField]
    private AudioClip crashSound;

    [SerializeField]
    private AudioClip playerHitSound;

    [SerializeField]
    private AudioClip levelCompleteSound;

    [SerializeField]
    private AudioClip levelTextShrinkSound;

    [SerializeField]
    private AudioClip moveSound;

    [SerializeField]
    private AudioClip buttonClickSound;

    [SerializeField]
    private AudioClip buttonHoverSound;

    [SerializeField]
    private AudioClip countdownTickSound;

    [SerializeField]
    private AudioClip countdownGoSound;

    public float MusicVolume { get; private set; } = 1f;
    public float SFXVolume { get; private set; } = 1f;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadVolumeValues();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        ApplyVolumeSettings();

        SubscribeActions();

        StartCoroutine(LoadMenuMusic());
    }

    private void OnDestroy()
    {
        if (Instance != this)
        {
            return;
        }

        UnsubscribeActions();
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;
    }

    #endregion


    #region Subscriptions

    private void SubscribeActions()
    {
        if (ActionsManager.Instance == null)
        {
            Debug.LogWarning("AudioManager: ActionsManager not found.");
            return;
        }

        ActionsManager.Instance.OnPlayerJump += PlayJumpSound;
        ActionsManager.Instance.OnPlayerMoved += PlayMoveSound;
        ActionsManager.Instance.OnGameOver += PlayGameOverSound;
        ActionsManager.Instance.OnPlayerHit += PlayPlayerHitSound;
        ActionsManager.Instance.OnLevelCompleted += PlayLevelCompleteSound;
        ActionsManager.Instance.OnGameWon += PlayLevelCompleteSound;
        ActionsManager.Instance.OnLevelTextShrinking += PlayLevelTextShrinkSound;
        ActionsManager.Instance.OnButtonClicked += PlayButtonClickSound;
        ActionsManager.Instance.OnButtonHovered += PlayButtonHoverSound;
        ActionsManager.Instance.OnCountdownTick += PlayCountdownTickSound;
        ActionsManager.Instance.OnCountdownGo += PlayCountdownGoSound;
    }

    private void UnsubscribeActions()
    {
        if (ActionsManager.Instance == null)
        {
            return;
        }

        ActionsManager.Instance.OnPlayerJump -= PlayJumpSound;
        ActionsManager.Instance.OnPlayerMoved -= PlayMoveSound;
        ActionsManager.Instance.OnGameOver -= PlayGameOverSound;
        ActionsManager.Instance.OnPlayerHit -= PlayPlayerHitSound;
        ActionsManager.Instance.OnLevelCompleted -= PlayLevelCompleteSound;
        ActionsManager.Instance.OnGameWon -= PlayLevelCompleteSound;
        ActionsManager.Instance.OnLevelTextShrinking -= PlayLevelTextShrinkSound;
        ActionsManager.Instance.OnButtonClicked -= PlayButtonClickSound;
        ActionsManager.Instance.OnButtonHovered -= PlayButtonHoverSound;
        ActionsManager.Instance.OnCountdownTick -= PlayCountdownTickSound;
        ActionsManager.Instance.OnCountdownGo -= PlayCountdownGoSound;
    }

    #endregion


    #region Listeners

    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    private void PlayJumpSound() =>
        PlaySoundEffect(jumpSound);

    private void PlayMoveSound() =>
        PlaySoundEffect(moveSound);

    private void PlayGameOverSound() =>
        PlaySoundEffect(crashSound);

    private void PlayPlayerHitSound() =>
        PlaySoundEffect(playerHitSound);

    private void PlayLevelCompleteSound() =>
        PlaySoundEffect(levelCompleteSound);

    private void PlayLevelTextShrinkSound() =>
        PlaySoundEffect(levelTextShrinkSound);

    private void PlayButtonClickSound() =>
        PlaySoundEffect(buttonClickSound);

    private void PlayButtonHoverSound() =>
        PlaySoundEffect(buttonHoverSound);

    private void PlayCountdownTickSound() =>
        PlaySoundEffect(countdownTickSound);

    private void PlayCountdownGoSound() =>
        PlaySoundEffect(countdownGoSound);

    #endregion


    #region Music

    private void PlayMusicForScene(string sceneName)
    {
        AudioClip music = GetMusicForScene(sceneName);

        if (music == null)
        {
            return;
        }

        if (musicSource.clip == music &&
            musicSource.isPlaying)
        {
            return;
        }

        musicSource.Stop();
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.Play();
    }

    private AudioClip GetMusicForScene(string sceneName)
    {
        switch (sceneName)
        {
            case SceneNames.Menu:
                return menuMusic;

            case SceneNames.Game:
                return gameMusic;

            case SceneNames.GameOver:
                return gameOverMusic;

            default:
                return null;
        }
    }

    #endregion


    #region Sound Effects

    private void PlaySoundEffect(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    #endregion


    #region Volume

    public void SetMusicVolume(float volume)
    {
        MusicVolume = SetVolume(
            MUSIC_VOLUME_PARAMETER,
            MUSIC_VOLUME_PREF,
            volume
        );
    }

    public void SetSFXVolume(float volume)
    {
        SFXVolume = SetVolume(
            SFX_VOLUME_PARAMETER,
            SFX_VOLUME_PREF,
            volume
        );
    }

    private float SetVolume(
        string mixerParameter,
        string playerPrefKey,
        float volume)
    {
        float normalizedVolume =
            Mathf.Clamp01(volume);

        ApplyMixerVolume(
            mixerParameter,
            normalizedVolume
        );

        PlayerPrefs.SetFloat(
            playerPrefKey,
            normalizedVolume
        );

        PlayerPrefs.Save();

        return normalizedVolume;
    }

    private void LoadVolumeValues()
    {
        MusicVolume = PlayerPrefs.GetFloat(
            MUSIC_VOLUME_PREF,
            1f
        );

        SFXVolume = PlayerPrefs.GetFloat(
            SFX_VOLUME_PREF,
            1f
        );
    }

    private void ApplyVolumeSettings()
    {
        ApplyMixerVolume(
            MUSIC_VOLUME_PARAMETER,
            MusicVolume
        );

        ApplyMixerVolume(
            SFX_VOLUME_PARAMETER,
            SFXVolume
        );
    }


    private void ApplyMixerVolume(string mixerParameter, float volume)
    {
        float normalizedVolume =
            Mathf.Clamp01(volume);

        float volumeDB =
            Mathf.Log10(
                Mathf.Max(
                    normalizedVolume,
                    MIN_NORMALIZED_VOLUME
                )
            ) * 20f;

        audioMixer.SetFloat(
            mixerParameter,
            volumeDB
        );
    }

    #endregion

    #region Async Music Loading

    private IEnumerator LoadMenuMusic()
    {
        yield return LoadMusicClip(
            "Audio/Music/menu_loop",
            clip => menuMusic = clip
        );

        // Consultamos la escena actual porque pudo cambiar
        // mientras se cargaba la música.
        PlayMusicForScene(
            SceneManager.GetActiveScene().name
        );
    }


    public IEnumerator LoadGameMusicAsync()
    {
        IsGameMusicReady = false;
        MusicLoadingProgress = 0f;

        if (gameMusic == null)
        {
            yield return LoadMusicClip(
                "Audio/Music/gameplay_loop",
                clip => gameMusic = clip
            );
        }

        if (gameMusic == null)
            yield break;

        MusicLoadingProgress = GAME_MUSIC_FIRST_CLIP_PROGRESS;

        if (gameOverMusic == null)
        {
            yield return LoadMusicClip(
                "Audio/Music/game_over",
                clip => gameOverMusic = clip
            );
        }

        if (gameOverMusic == null)
            yield break;

        MusicLoadingProgress = 1f;
        IsGameMusicReady = true;
    }

    private IEnumerator LoadMusicClip(
        string resourcePath,
        Action<AudioClip> onLoaded)
    {
        ResourceRequest request =
            Resources.LoadAsync<AudioClip>(resourcePath);

        yield return request;

        AudioClip clip = request.asset as AudioClip;

        if (clip == null)
        {
            Debug.LogError(
                "AudioManager: no se encontró " + resourcePath,
                this
            );

            yield break;
        }

        if (clip.loadState == AudioDataLoadState.Unloaded)
        {
            clip.LoadAudioData();
        }

        while (clip.loadState == AudioDataLoadState.Loading)
        {
            yield return null;
        }

        if (clip.loadState != AudioDataLoadState.Loaded)
        {
            Debug.LogError(
                "AudioManager: no se pudo cargar " + resourcePath,
                this
            );

            yield break;
        }

        onLoaded(clip);
    }

    #endregion
}
