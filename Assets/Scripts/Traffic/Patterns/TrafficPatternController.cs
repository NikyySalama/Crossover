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
    private List<VehicleSpawner> spawners;

    [SerializeField]
    private int repetitions = 2;

    private readonly Dictionary<TrafficLane, VehicleSpawner>
        spawnerByLane =
            new Dictionary<TrafficLane, VehicleSpawner>();

    private Coroutine patternCoroutine;

    public int CompletedSteps { get; private set; }

    public int TotalSteps =>
        trafficPattern != null
            ? trafficPattern.StepCount * repetitions
            : 0;

    public bool IsRunning =>
        patternCoroutine != null;

    #endregion


    #region Events

    public event Action PatternCompleted;

    public event Action<
        TrafficPatternController,
        int,
        int
    > ProgressChanged;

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
        spawnerByLane.Clear();

        foreach (VehicleSpawner spawner in spawners)
        {
            if (spawner == null)
            {
                continue;
            }

            if (spawnerByLane.ContainsKey(spawner.Lane))
            {
                Debug.LogWarning(
                    "Duplicate spawner for lane: " +
                    spawner.Lane,
                    this
                );

                continue;
            }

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
        if (IsRunning)
        {
            return;
        }

        if (trafficPattern == null ||
            TotalSteps == 0)
        {
            Debug.LogWarning(
                "TrafficPatternController has no valid pattern.",
                this
            );
            return;
        }

        CompletedSteps = 0;
        NotifyProgressChanged();

        patternCoroutine =
            StartCoroutine(PlayPattern());
    }

    public void StopPattern()
    {
        if (!IsRunning)
        {
            return;
        }

        StopCoroutine(patternCoroutine);
        patternCoroutine = null;
    }

    private IEnumerator PlayPattern()
    {
        for (int repetition = 0;
             repetition < repetitions;
             repetition++)
        {
            foreach (TrafficStep step in trafficPattern.Steps)
            {
                SpawnStep(step);

                yield return new WaitForSeconds(
                    step.DelayAfterStep
                );

                CompletedSteps++;
                NotifyProgressChanged();
            }
        }

        patternCoroutine = null;
        PatternCompleted?.Invoke();
    }

    private void SpawnStep(TrafficStep step)
    {
        List<PendingVehicleSpawn> pendingSpawns =
            new List<PendingVehicleSpawn>();

        foreach (TrafficSpawnRequest request in step.Spawns)
        {
            if (!spawnerByLane.TryGetValue(
                    request.Lane,
                    out VehicleSpawner spawner
                ))
            {
                Debug.LogWarning(
                    "No spawner configured for lane: " +
                    request.Lane,
                    this
                );

                continue;
            }

            if (!spawner.CanSpawn())
            {
                continue;
            }

            pendingSpawns.Add(
                new PendingVehicleSpawn(
                    spawner,
                    request.VehicleType
                )
            );
        }

        foreach (PendingVehicleSpawn pendingSpawn
                 in pendingSpawns)
        {
            pendingSpawn.Spawner.Spawn(
                pendingSpawn.VehicleType
            );
        }
    }

    private void NotifyProgressChanged()
    {
        ProgressChanged?.Invoke(
            this,
            CompletedSteps,
            TotalSteps
        );
    }

    private class PendingVehicleSpawn
    {
        #region Properties

        public VehicleSpawner Spawner { get; }

        public VehicleType VehicleType { get; }

        #endregion


        #region Constructor

        public PendingVehicleSpawn(
            VehicleSpawner spawner,
            VehicleType vehicleType)
        {
            Spawner = spawner;
            VehicleType = vehicleType;
        }

        #endregion
    }

    #endregion
}
