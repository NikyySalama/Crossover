using UnityEngine;

public class AudioSettingsModalController : MonoBehaviour
{
    [SerializeField]
    private GameObject audioSettingsModal;

    private void Start()
    {
        audioSettingsModal.SetActive(false);
    }

    public void OpenSettings()
    {
        audioSettingsModal.SetActive(true);
    }

    public void CloseSettings()
    {
        audioSettingsModal.SetActive(false);
    }
}