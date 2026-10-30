using UnityEngine;

public class TransitionCameraTargetController : MonoBehaviour
{
    #region Constants

    private const float MIN_SQR_DIRECTION_MAGNITUDE = 0.001f;

    #endregion


    #region Properties

    [Header("Camera Target")]
    [SerializeField]
    private Transform cameraTarget;

    [SerializeField]
    private float cameraTargetHeight = 1f;

    [SerializeField]
    private float cameraLookAhead = 1.5f;

    #endregion


    #region Camera

    public void UpdateCameraTarget(
        Vector3 pathPosition,
        Vector3 forward,
        Vector3 fallbackForward)
    {
        if (cameraTarget == null)
        {
            return;
        }

        if (forward.sqrMagnitude <
            MIN_SQR_DIRECTION_MAGNITUDE)
        {
            forward = fallbackForward;
        }

        cameraTarget.position =
            pathPosition +
            forward * cameraLookAhead +
            Vector3.up * cameraTargetHeight;

        cameraTarget.rotation =
            Quaternion.LookRotation(
                forward,
                Vector3.up
            );
    }

    #endregion
}