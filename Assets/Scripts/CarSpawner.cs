using UnityEngine;
using System.Collections;

public class CarSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject carPrefab;

    [SerializeField]
    private SpawnStats stats;
    [SerializeField]
    private float spawnCheckRadius = 1.5f;
    [SerializeField]
    private LayerMask carLayer;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            if (CanSpawnCar())
            {
                Instantiate(
                    carPrefab,
                    transform.position,
                    transform.rotation
                );
            }

            yield return new WaitForSeconds(stats.SpawnInterval);
        }
    }
    private bool CanSpawnCar()
    {
        return !Physics.CheckSphere(
            transform.position,
            spawnCheckRadius,
            carLayer
        );
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position,
            spawnCheckRadius
        );
    }
}