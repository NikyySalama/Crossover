using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    #region Unity Methods

    private void OnCollisionEnter(Collision collision)
    {
        CarMovement car =
            collision.gameObject.GetComponentInParent<CarMovement>();

        if (car != null)
        {
            GameManager.Instance.GameOver();
        }
    }

    #endregion
}