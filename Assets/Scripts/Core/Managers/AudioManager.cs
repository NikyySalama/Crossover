using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    #region Audio Sources

    [Header("Audio Sources")]

    [SerializeField]
    private AudioSource musicSource;

    [SerializeField]
    private AudioSource sfxSource;

    #endregion


    #region Music

    [Header("Music")]

    [SerializeField]
    private AudioClip menuMusic;

    [SerializeField]
    private AudioClip gameMusic;

    [SerializeField]
    private AudioClip gameOverMusic;

    #endregion


    #region Sound Effects

    [Header("Sound Effects")]

    [SerializeField]
    private AudioClip jumpSound;

    [SerializeField]
    private AudioClip crashSound;

    [SerializeField]
    private AudioClip levelCompleteSound;

    [SerializeField]
    private AudioClip moveSound;

    [SerializeField]
    private AudioClip buttonClickSound;

    [SerializeField]
    private AudioClip buttonHoverSound;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);

            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        SubscribeActions();

        PlayMusicForScene(
            SceneManager.GetActiveScene()
        );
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
            Debug.LogWarning(
                "AudioManager: ActionsManager not found."
            );

            return;
        }

        ActionsManager.Instance.OnPlayerJump += PlayJumpSound;
        ActionsManager.Instance.OnPlayerMoved += PlayMoveSound;

        ActionsManager.Instance.OnGameOver += PlayGameOverSound;
        ActionsManager.Instance.OnLevelCompleted += PlayLevelCompleteSound;
        
        ActionsManager.Instance.OnButtonClicked += PlayButtonClickSound;
        ActionsManager.Instance.OnButtonHovered += PlayButtonHoverSound;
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
        ActionsManager.Instance.OnLevelCompleted -= PlayLevelCompleteSound;

        ActionsManager.Instance.OnButtonClicked -= PlayButtonClickSound;
        ActionsManager.Instance.OnButtonHovered -= PlayButtonHoverSound;
    }

    #endregion


    #region Listeners

    private void PlayJumpSound()
    {
        PlaySoundEffect(jumpSound);
    }

    private void PlayGameOverSound()
    {
        PlaySoundEffect(crashSound);
    }

    private void PlayLevelCompleteSound()
    {
        PlaySoundEffect(levelCompleteSound);
    }

    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode)
    {
        PlayMusicForScene(scene);
    }

    private void PlayMoveSound()
    {
        PlaySoundEffect(moveSound);
    }

    private void PlayButtonClickSound()
    {
        PlaySoundEffect(buttonClickSound);
    }

    private void PlayButtonHoverSound()
    {
        PlaySoundEffect(buttonHoverSound);
    }

    #endregion


    #region Music

    private void PlayMusicForScene(Scene scene)
    {
        AudioClip music = null;

        if (scene.name == "Menu")
        {
            music = menuMusic;
        }
        else if (scene.name == "GameOver")
        {
            music = gameOverMusic;
        }
        else if (
            scene.name == "Game" ||
            scene.name.StartsWith("Level"))
        {
            music = gameMusic;
        }

        if (music == null)
        {
            Debug.LogWarning(
                "AUDIO: No music configured for scene "
                + scene.name
            );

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

    #endregion


    #region Sound Effects

    private void PlaySoundEffect(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning(
                "AUDIO: Sound effect is null."
            );

            return;
        }

        sfxSource.PlayOneShot(clip);
    }

    #endregion
}