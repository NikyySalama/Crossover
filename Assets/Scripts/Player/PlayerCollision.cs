using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    #region Unity Methods

    private void OnCollisionEnter(Collision collision)
    {
        VehicleMovement car =
            collision.gameObject.GetComponentInParent<VehicleMovement>();

        if (car != null)
        {
            GameManager.Instance.GameOver();
        }
    }

    #endregion
}