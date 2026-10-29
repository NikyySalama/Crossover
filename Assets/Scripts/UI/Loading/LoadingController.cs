using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingController : MonoBehaviour
{
    #region Constants

    private const float AUDIO_LOADING_WEIGHT = 0.5f;
    private const float SCENE_LOADING_WEIGHT = 1f - AUDIO_LOADING_WEIGHT;

    private const float SCENE_READY_PROGRESS = 0.9f;

    #endregion

    #region Properties

    [SerializeField]
    private Image progressBarFill;

    [SerializeField]
    private TMP_Text progressText;

    [SerializeField]
    private TMP_Text continueText;

    #endregion


    #region Unity Methods

    private void Start()
    {
        continueText.gameObject.SetActive(false);

        StartCoroutine(
            LoadTargetScene()
        );
    }

    #endregion


    #region Loading

    private IEnumerator LoadTargetScene()
    {
        string targetScene =
            LoadingSceneData.TargetScene;

        if (string.IsNullOrEmpty(targetScene))
        {
            Debug.LogError(
                "LoadingController: no target scene was configured.",
                this
            );

            yield break;
        }

        UpdateProgress(0f);

        if (targetScene == SceneNames.Game)
        {
            AudioManager audioManager = AudioManager.Instance;

            if (audioManager == null)
            {
                Debug.LogError(
                    "LoadingController: AudioManager not found. " +
                    "Iniciá el juego desde Menu.",
                    this
                );

                yield break;
            }

            // First phase: music loading.
            IEnumerator audioLoading =
                audioManager.LoadGameMusicAsync();

            while (audioLoading.MoveNext())
            {
                UpdateProgress(
                    audioManager.MusicLoadingProgress *
                    AUDIO_LOADING_WEIGHT
                );

                yield return audioLoading.Current;
            }

            if (!audioManager.IsGameMusicReady)
            {
                progressText.text = "Error al cargar el audio";
                yield break;
            }
        }

        UpdateProgress(AUDIO_LOADING_WEIGHT);

        // Second phase: scene loading.
        AsyncOperation operation =
            SceneManager.LoadSceneAsync(targetScene);

        operation.allowSceneActivation = false;

        while (operation.progress < SCENE_READY_PROGRESS)
        {
            float sceneProgress =
                Mathf.Clamp01(
                    operation.progress /
                    SCENE_READY_PROGRESS
                );

            UpdateProgress(
                AUDIO_LOADING_WEIGHT +
                sceneProgress * SCENE_LOADING_WEIGHT
            );

            yield return null;
        }

        UpdateProgress(1f);

        if (LoadingSceneData.WaitForConfirmation)
        {
            continueText.gameObject.SetActive(true);

            while (!Input.GetKeyDown(KeyCode.Space))
            {
                yield return null;
            }
        }

        LoadingSceneData.Clear();

        operation.allowSceneActivation = true;
    }

    #endregion


    #region UI

    private void UpdateProgress(float progress)
    {
        progressBarFill.fillAmount =
            progress;

        progressText.text =
            Mathf.RoundToInt(
                progress * 100f
            ) + "%";
    }

    #endregion
}