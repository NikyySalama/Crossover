using UnityEngine;

public class CarDestroyZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        CarMovement car = other.GetComponentInParent<CarMovement>();

        if (car != null)
        {
            Destroy(car.gameObject);
        }
    }
}
