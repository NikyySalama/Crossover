using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingController : MonoBehaviour
{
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

            // Primera mitad de la barra: música.
            IEnumerator audioLoading =
                audioManager.LoadGameMusicAsync();

            while (audioLoading.MoveNext())
            {
                UpdateProgress(
                    audioManager.MusicLoadingProgress * 0.5f
                );

                yield return audioLoading.Current;
            }

            if (!audioManager.IsGameMusicReady)
            {
                progressText.text = "Error al cargar el audio";
                yield break;
            }
        }

        UpdateProgress(0.5f);

        // Segunda mitad de la barra: escena.
        AsyncOperation operation =
            SceneManager.LoadSceneAsync(targetScene);

        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f)
        {
            float sceneProgress =
                Mathf.Clamp01(operation.progress / 0.9f);

            UpdateProgress(
                0.5f + sceneProgress * 0.5f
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