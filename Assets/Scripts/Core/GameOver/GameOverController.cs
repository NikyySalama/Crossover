using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Retry();
        }
    }
    public void Retry()
    {
        if (!string.IsNullOrEmpty(GameSession.CurrentLevelScene))
        {
            SceneManager.LoadScene(
                GameSession.CurrentLevelScene
            );
        }
    }
}