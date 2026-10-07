using System.Collections;
using TMPro;
using UnityEngine;

public class CountdownController : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private TMP_Text countdownText;

    [SerializeField]
    private float numberDuration = 0.7f;

    [SerializeField]
    private float goDuration = 0.5f;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        Hide();
    }

    #endregion


    #region Countdown

    public IEnumerator PlayCountdown()
    {
        gameObject.SetActive(true);

        yield return ShowValue("3");
        yield return ShowValue("2");
        yield return ShowValue("1");

        countdownText.text = "...";

        ActionsManager.Instance?.CountdownGo();

        yield return new WaitForSeconds(
            goDuration
        );

        Hide();
    }

    private IEnumerator ShowValue(string value)
    {
        countdownText.text = value;

        ActionsManager.Instance?.CountdownTick();

        yield return new WaitForSeconds(
            numberDuration
        );
    }

    #endregion


    #region UI

    private void Hide()
    {
        countdownText.text = "";
        gameObject.SetActive(false);
    }

    #endregion
}