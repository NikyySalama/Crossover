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

    [SerializeField] private WindTreeController windTrees;
    [SerializeField] private FinalStormController finalStorm;

    private readonly Dictionary<TrafficLane, VehicleSpawner>
        spawnerByLane =
            new Dictionary<TrafficLane, VehicleSpawner>();

    private Coroutine patternCoroutine;

    private readonly List<GameObject> spawnedVehicles =
        new List<GameObject>();

    public int CompletedSteps { get; private set; }

    public float RemainingSpawnTime { get; private set; }

    public int TotalSteps =>
        trafficPattern != null
            ? trafficPattern.StepCount * repetitions
            : 0;

    public bool IsRunning =>
        patternCoroutine != null;

    #endregion


    #region Events

    public event Action PatternCompleted;

    public event Action SpawningCompleted;

    public event Action SpawningFinishing;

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
        StartPattern(0f);
    }

    public void StartPattern(float finishingNoticeTime)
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
        RemainingSpawnTime = 0f;
        foreach (TrafficStep step in trafficPattern.Steps)
        {
            RemainingSpawnTime += step.DelayAfterStep * repetitions;
        }
        NotifyProgressChanged();

        patternCoroutine =
            StartCoroutine(PlayPattern(Mathf.Max(0f, finishingNoticeTime)));
    }

    public void StopPattern()
    {
        windTrees?.CancelGust();
        finalStorm?.CancelWave();
        if (!IsRunning)
        {
            return;
        }

        StopCoroutine(patternCoroutine);
        patternCoroutine = null;
    }

    public void StopAndRetirePattern()
    {
        StopPattern();

        foreach (GameObject vehicle in spawnedVehicles)
        {
            if (vehicle != null)
            {
                VehicleMovement movement = vehicle.GetComponent<VehicleMovement>();

                if (movement != null)
                {
                    movement.Retire();
                }
                else
                {
                    Destroy(vehicle);
                }
            }
        }

        spawnedVehicles.Clear();
    }

    private IEnumerator PlayPattern(float finishingNoticeTime)
    {
        // Keep authored intervals on the same clock as vehicle movement. Absolute
        // deadlines avoid adding a rendered frame of delay to every short step.
        double nextStepTime = Time.fixedTimeAsDouble;
        double endTime = nextStepTime + RemainingSpawnTime;
        bool finishingNotified = false;
        var nextPhysicsStep = new WaitForFixedUpdate();

        void UpdateRemainingTime()
        {
            RemainingSpawnTime = Mathf.Max(0f, (float)(endTime - Time.fixedTimeAsDouble));
            if (!finishingNotified && RemainingSpawnTime <= finishingNoticeTime + 0.00001f)
            {
                finishingNotified = true;
                SpawningFinishing?.Invoke();
            }
        }

        for (int repetition = 0;
             repetition < repetitions;
             repetition++)
        {
            foreach (TrafficStep step in trafficPattern.Steps)
            {
                if (step.StormWave && finalStorm != null) finalStorm.BeginWave();
                if (step.WindTree && windTrees != null)
                {
                    windTrees.BeginGust(step.TreeApproach);
                }
                SpawnStep(step);

                nextStepTime += step.DelayAfterStep;
                while (Time.fixedTimeAsDouble + 0.00001 < nextStepTime)
                {
                    UpdateRemainingTime();
                    yield return nextPhysicsStep;
                }

                UpdateRemainingTime();
                CompletedSteps++;
                NotifyProgressChanged();
            }
        }

        RemainingSpawnTime = 0f;
        if (!finishingNotified)
        {
            SpawningFinishing?.Invoke();
        }

        SpawningCompleted?.Invoke();

        // Repetitions keep their normal rhythm. Drain traffic only at the end,
        // while the current stage's destroy zones and player controls are active.
        yield return new WaitUntil(() => !HasActiveVehicles() && (windTrees == null || !windTrees.IsBusy)
            && (finalStorm == null || !finalStorm.IsBusy));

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
            GameObject vehicle = pendingSpawn.Spawner.Spawn(
                pendingSpawn.VehicleType
            );

            if (vehicle != null)
            {
                spawnedVehicles.Add(vehicle);
            }
        }
    }

    private bool HasActiveVehicles()
    {
        spawnedVehicles.RemoveAll(vehicle => vehicle == null);
        return spawnedVehicles.Count > 0;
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
