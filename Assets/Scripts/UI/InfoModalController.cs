using UnityEngine;

public class InfoModalController : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private GameObject infoModal;

    #endregion


    #region Unity Methods

    private void Start()
    {
        infoModal.SetActive(false);
    }

    private void Update()
    {
        if (infoModal.activeSelf &&
            Input.GetKeyDown(KeyCode.Escape))
        {
            CloseInfo();
        }
    }

    #endregion


    #region Methods

    public void OpenInfo()
    {
        infoModal.SetActive(true);
    }

    public void CloseInfo()
    {
        infoModal.SetActive(false);
    }

    #endregion
}