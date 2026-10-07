using UnityEngine;

public class VehicleDestroyZone : MonoBehaviour
{
    #region Unity Methods

    private void OnTriggerEnter(Collider other)
    {
        VehicleMovement car =
            other.GetComponentInParent<VehicleMovement>();

        if (car != null)
        {
            Destroy(car.gameObject);
        }
    }

    #endregion
}
