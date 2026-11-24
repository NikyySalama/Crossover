using UnityEngine;

[RequireComponent(typeof(PlayerLives))]
public class PlayerCollision : MonoBehaviour
{
    #region Properties

    private PlayerLives playerLives;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        playerLives =
            GetComponent<PlayerLives>();
    }

    private void OnTriggerEnter(
        Collider other)
    {
        VehicleMovement vehicle =
            other.GetComponentInParent<
                VehicleMovement
            >();

        if (vehicle == null)
        {
            return;
        }

        playerLives.TakeHit(vehicle.transform.forward);
    }

    #endregion
}
