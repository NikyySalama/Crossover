using System.Collections;
using TMPro;
using UnityEngine;

public class CountdownController : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private TMP_Text countdownText;

    [Header("Countdown")]
    [Min(1)]
    [SerializeField]
    private int startNumber = 3;

    [Min(0f)]
    [SerializeField]
    private float numberDuration = 0.7f;

    [Min(0f)]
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

    public void CancelCountdown()
    {
        Hide();
    }

    public IEnumerator PlayCountdown()
    {
        gameObject.SetActive(true);

        for (int number = startNumber; number > 0; number--)
        {
            yield return ShowValue(
                number.ToString()
            );
        }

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
