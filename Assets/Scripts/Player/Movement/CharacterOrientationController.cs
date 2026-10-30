using UnityEngine;

public class CharacterOrientationController : MonoBehaviour
{
    #region Constants

    private const float MIN_SQR_DIRECTION_MAGNITUDE = 0.001f;

    #endregion


    #region Properties

    [Header("Visual")]
    [SerializeField]
    private Transform characterVisual;

    [SerializeField]
    private float visualRotationOffsetY = 90f;

    private Quaternion originalVisualRotation;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        if (characterVisual == null)
        {
            Debug.LogError(
                "CharacterOrientationController: " +
                "Character Visual is not assigned.",
                this
            );

            enabled = false;
            return;
        }

        originalVisualRotation =
            characterVisual.localRotation;
    }

    #endregion


    #region Orientation

    public void UpdateOrientation(Vector3 forward)
    {
        if (characterVisual == null ||
            forward.sqrMagnitude <
            MIN_SQR_DIRECTION_MAGNITUDE)
        {
            return;
        }

        characterVisual.rotation =
            Quaternion.LookRotation(
                forward,
                Vector3.up
            ) *
            Quaternion.Euler(
                0f,
                visualRotationOffsetY,
                0f
            );
    }

    public void RestoreOriginalRotation()
    {
        if (characterVisual == null)
        {
            return;
        }

        characterVisual.localRotation =
            originalVisualRotation;
    }

    #endregion
}