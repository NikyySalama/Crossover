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

    [SerializeField]
    private int repetitions = 1;

    [SerializeField]
    private LevelHUD levelHUD;

    private Dictionary<TrafficLane, CarSpawner> spawnerByLane;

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


    #region Initialization

    private void InitializeSpawners()
    {
        spawnerByLane =
            new Dictionary<TrafficLane, CarSpawner>();

        foreach (CarSpawner spawner in spawners)
        {
            spawnerByLane.Add(
                spawner.Lane,
                spawner
            );
        }
    }

    #endregion


    #region Pattern

    private IEnumerator PlayPattern()
    {
        int totalSteps =
            trafficPattern.Steps.Count * repetitions;

        int completedSteps = 0;

        levelHUD.SetProgress(0f);

        for (int repetition = 0;
             repetition < repetitions;
             repetition++)
        {
            foreach (TrafficStep step in trafficPattern.Steps)
            {
                SpawnStep(step);

                yield return new WaitForSeconds(
                    step.delayAfterStep
                );

                completedSteps++;

                float progress =
                    (float)completedSteps / totalSteps;

                levelHUD.SetProgress(progress);
            }
        }

        Debug.Log("Traffic pattern completed.");

        ActionsManager.Instance?.LevelCompleted();
    }

    private void SpawnStep(TrafficStep step)
    {
        foreach (TrafficLane lane in step.lanes)
        {
            if (spawnerByLane.TryGetValue(
                lane,
                out CarSpawner spawner))
            {
                spawner.TrySpawn();
            }
        }
    }

    #endregion
}