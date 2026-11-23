using UnityEngine;

public class GameOverController : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private ScenesAdministrator scenesAdministrator;

    #endregion


    #region Unity Methods

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            scenesAdministrator.LoadMenu();
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            Retry();
        }
    }

    #endregion


    #region Actions

    public void Retry()
    {
        scenesAdministrator.RetryGame();
    }

    #endregion
}
