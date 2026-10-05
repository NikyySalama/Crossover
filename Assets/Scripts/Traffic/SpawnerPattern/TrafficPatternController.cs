using System;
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
    private int repetitions = 2;

    private Dictionary<TrafficLane, CarSpawner> spawnerByLane;

    private Coroutine patternCoroutine;

    #endregion


    #region Public Properties

    public int TotalSteps =>
        trafficPattern.Steps.Count * repetitions;

    #endregion


    #region Events

    public event Action PatternCompleted;

    public event Action<int, int> ProgressChanged;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        InitializeSpawners();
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

    public void StartPattern()
    {
        if (patternCoroutine != null)
        {
            return;
        }

        patternCoroutine =
            StartCoroutine(PlayPattern());
    }

    public void StopPattern()
    {
        if (patternCoroutine == null)
        {
            return;
        }

        StopCoroutine(patternCoroutine);

        patternCoroutine = null;
    }

    private IEnumerator PlayPattern()
    {
        int completedSteps = 0;

        ProgressChanged?.Invoke(
            completedSteps,
            TotalSteps
        );

        for (int repetition = 0;
             repetition < repetitions;
             repetition++)
        {
            foreach (TrafficStep step
                     in trafficPattern.Steps)
            {
                SpawnStep(step);

                yield return new WaitForSeconds(
                    step.delayAfterStep
                );

                completedSteps++;

                ProgressChanged?.Invoke(
                    completedSteps,
                    TotalSteps
                );
            }
        }

        patternCoroutine = null;

        PatternCompleted?.Invoke();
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