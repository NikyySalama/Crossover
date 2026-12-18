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
        FlyingDebrisHazard debris = other.GetComponentInParent<FlyingDebrisHazard>();
        if (debris != null) { debris.TryHit(playerLives); return; }
        RollingTreeHazard tree = other.GetComponentInParent<RollingTreeHazard>();
        if (tree != null)
        {
            tree.TryHit(playerLives);
            return;
        }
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

    private void OnTriggerStay(Collider other)
    {
        other.GetComponentInParent<RollingTreeHazard>()?.TryHit(playerLives);
        other.GetComponentInParent<FlyingDebrisHazard>()?.TryHit(playerLives);
    }

    #endregion
}
