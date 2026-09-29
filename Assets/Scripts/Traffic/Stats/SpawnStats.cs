using UnityEngine;

[CreateAssetMenu(
    fileName = "SpawnStats",
    menuName = "Stats/Spawn"
)]
public class SpawnStats : ScriptableObject
{
    [SerializeField]
    private float spawnInterval;

    public float SpawnInterval => spawnInterval;
}
