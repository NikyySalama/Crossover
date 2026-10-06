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

    public bool CanSpawn()
    {
        if (carPrefab == null)
        {
            return false;
        }

        return !Physics.CheckSphere(
            transform.position,
            spawnCheckRadius,
            carLayer,
            QueryTriggerInteraction.Ignore
        );
    }

    public void Spawn()
    {
        if (carPrefab == null)
        {
            return;
        }

        Instantiate(
            carPrefab,
            transform.position,
            transform.rotation
        );
    }

    public bool TrySpawn()
    {
        if (!CanSpawn())
        {
            return false;
        }

        Spawn();

        return true;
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