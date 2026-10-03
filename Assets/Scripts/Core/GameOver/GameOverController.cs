using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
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