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
                "LoadingController: " +
                "no target scene was configured.",
                this
            );

            yield break;
        }

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(
                targetScene
            );

        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f)
        {
            float progress =
                Mathf.Clamp01(
                    operation.progress / 0.9f
                );

            UpdateProgress(progress);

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