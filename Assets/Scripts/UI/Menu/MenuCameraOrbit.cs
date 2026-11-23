using UnityEngine;

public class MenuCameraOrbit : MonoBehaviour
{
    [SerializeField]
    private float rotationSpeed = 1.5f;

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.unscaledDeltaTime, Space.Self);
    }
}
