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

    #endregion


    #region Unity Methods

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        SubscribeEvents();

        PlayMusicForScene(
            SceneManager.GetActiveScene()
        );
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }

    #endregion


    #region Subscriptions

    private void SubscribeEvents()
    {
        if (ActionsManager.Instance == null)
        {
            return;
        }

        ActionsManager.Instance.OnPlayerJump += PlayJumpSound;
        ActionsManager.Instance.OnGameOver += PlayGameOverSound;
        ActionsManager.Instance.OnLevelCompleted += PlayLevelCompleteSound;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void UnsubscribeEvents()
    {
        if (ActionsManager.Instance != null)
        {
            ActionsManager.Instance.OnPlayerJump -= PlayJumpSound;
            ActionsManager.Instance.OnGameOver -= PlayGameOverSound;
            ActionsManager.Instance.OnLevelCompleted -= PlayLevelCompleteSound;
        }

        SceneManager.sceneLoaded -= OnSceneLoaded;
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

    #endregion


    #region Music

    private void PlayMusicForScene(Scene scene)
    {
        AudioClip music = null;

        switch (scene.name)
        {
            case "Menu":
                music = menuMusic;
                break;

            case "GameOver":
                music = gameOverMusic;
                break;

            case "Game":
                music = gameMusic;
                break;
        }

        if (music == null)
        {
            return;
        }

        if (musicSource.clip == music &&
            musicSource.isPlaying)
        {
            return;
        }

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
            return;
        }

        sfxSource.PlayOneShot(clip);
    }

    #endregion
}