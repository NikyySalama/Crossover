using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class VictoryController : MonoBehaviour
{
    private static readonly int VictoryIntro = Animator.StringToHash("LevelCompleteIntro");

    [Header("Celebration")]
    [SerializeField]
    private CinemachineCamera victoryCamera;

    [SerializeField]
    private Transform playerVisual;

    [SerializeField]
    private ParticleSystem confettiPrefab;

    [SerializeField]
    private Vector3 confettiOffset = new Vector3(0f, 1.8f, 0f);

    [Header("Navigation")]
    [SerializeField]
    private Animator victoryTitleAnimator;

    [SerializeField]
    private GameObject victoryButtons;

    [SerializeField]
    private ScenesAdministrator scenesAdministrator;

    [SerializeField, Min(0f)]
    private float buttonsDelay = 2f;

    private void Start()
    {
        victoryTitleAnimator.gameObject.SetActive(false);
        victoryButtons.SetActive(false);

        if (ActionsManager.Instance != null)
        {
            ActionsManager.Instance.OnGameWon += HandleGameWon;
        }
    }

    private void OnDestroy()
    {
        if (ActionsManager.Instance != null)
        {
            ActionsManager.Instance.OnGameWon -= HandleGameWon;
        }
    }

    private void HandleGameWon()
    {
        StartCoroutine(ShowVictory());
    }

    private IEnumerator ShowVictory()
    {
        victoryTitleAnimator.gameObject.SetActive(true);
        victoryTitleAnimator.Play(VictoryIntro, 0, 0f);

        Vector3 facing = -victoryCamera.transform.forward;
        facing.y = 0f;
        playerVisual.rotation = Quaternion.LookRotation(facing);
        victoryCamera.gameObject.SetActive(true);

        Instantiate(confettiPrefab, playerVisual.position + confettiOffset, Quaternion.identity);

        yield return new WaitForSeconds(buttonsDelay);

        victoryButtons.SetActive(true);
    }

    public void Retry()
    {
        scenesAdministrator.RetryGame();
    }

    public void Menu()
    {
        scenesAdministrator.LoadMenu();
    }
}
