using UnityEngine;
using UnityEngine.Serialization;

public abstract class ModalController : MonoBehaviour
{
    #region Properties

    [FormerlySerializedAs("infoModal")]
    [FormerlySerializedAs("audioSettingsModal")]
    [SerializeField]
    private GameObject modal;

    protected virtual bool CloseOnEscape => true;

    #endregion


    #region Unity Methods

    protected virtual void Start()
    {
        Close();
    }

    protected virtual void Update()
    {
        if (CloseOnEscape &&
            modal.activeSelf &&
            Input.GetKeyDown(KeyCode.Escape))
        {
            Close();
        }
    }

    #endregion


    #region Modal API

    protected void Open()
    {
        modal.SetActive(true);
    }

    protected void Close()
    {
        modal.SetActive(false);
    }

    #endregion
}
