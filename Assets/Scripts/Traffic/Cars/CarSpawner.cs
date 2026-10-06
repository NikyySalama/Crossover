using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private TrafficLane lane;

    [SerializeField]
    private GameObject carPrefab;

    [SerializeField]
    private float spawnCheckRadius = 1.5f;

    [SerializeField]
    private LayerMask carLayer;

    public TrafficLane Lane => lane;

    #endregion


    #region Spawn

    public bool TrySpawn()
    {
        if (carPrefab == null ||
            !CanSpawnCar())
        {
            return false;
        }

        Instantiate(
            carPrefab,
            transform.position,
            transform.rotation
        );

        return true;
    }

    private bool CanSpawnCar()
    {
        return !Physics.CheckSphere(
            transform.position,
            spawnCheckRadius,
            carLayer,
            QueryTriggerInteraction.Ignore
        );
    }

    #endregion


    #region Gizmos

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position,
            spawnCheckRadius
        );
    }

    #endregion
}
