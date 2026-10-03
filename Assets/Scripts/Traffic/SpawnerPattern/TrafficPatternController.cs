using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrafficPatternController : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private TrafficPattern trafficPattern;

    [SerializeField]
    private List<CarSpawner> spawners;

    private Dictionary<TrafficLane, CarSpawner> spawnerByLane;

    [SerializeField]
    private int repetitions = 1;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        InitializeSpawners();
    }

    private void Start()
    {
        StartCoroutine(PlayPattern());
    }

    #endregion


    #region Methods

    private void InitializeSpawners()
    {
        spawnerByLane = new Dictionary<TrafficLane, CarSpawner>();

        foreach (CarSpawner spawner in spawners)
        {
            spawnerByLane.Add(
                spawner.Lane,
                spawner
            );
        }
    }

    private IEnumerator PlayPattern()
    {
        for (int repetition = 0; repetition < repetitions; repetition++)
        {
            foreach (TrafficStep step in trafficPattern.Steps)
            {
                SpawnStep(step);

                yield return new WaitForSeconds(
                    step.delayAfterStep
                );
            }
        }
        Debug.Log("Traffic pattern completed.");
    }

    private void SpawnStep(TrafficStep step)
    {
        foreach (TrafficLane lane in step.lanes)
        {
            if (spawnerByLane.TryGetValue(
                lane,
                out CarSpawner spawner
            ))
            {
                spawner.TrySpawn();
            }
        }
    }

    #endregion
}