using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelProgressController : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private LevelHUD levelHUD;

    [SerializeField]
    private int levelNumber = 1;

    [SerializeField]
    private List<TrafficPatternController> trafficSegments;

    private readonly Dictionary<TrafficPatternController, int>
        completedStepsBySegment =
            new Dictionary<TrafficPatternController, int>();

    private bool isActive;

    #endregion


    #region Getters

    public bool IsActive => isActive;

    public int LevelNumber => levelNumber;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        InitializeSegments();
    }

    private void OnEnable()
    {
        SubscribeEvents();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
        isActive = false;
    }

    #endregion


    #region Initialization

    private void InitializeSegments()
    {
        completedStepsBySegment.Clear();

        foreach (TrafficPatternController segment in trafficSegments)
        {
            if (segment != null &&
                !completedStepsBySegment.ContainsKey(segment))
            {
                completedStepsBySegment.Add(segment, 0);
            }
        }
    }

    #endregion


    #region Subscriptions

    private void SubscribeEvents()
    {
        foreach (TrafficPatternController segment in trafficSegments)
        {
            if (segment != null)
            {
                segment.ProgressChanged += OnSegmentProgressChanged;
            }
        }
    }

    private void UnsubscribeEvents()
    {
        foreach (TrafficPatternController segment in trafficSegments)
        {
            if (segment != null)
            {
                segment.ProgressChanged -= OnSegmentProgressChanged;
            }
        }
    }

    #endregion


    #region Progress

    public void Activate(int segmentIndex)
    {
        isActive = true;

        levelHUD.Prepare(levelNumber);

        ResetFromSegment(segmentIndex);
    }

    public void Deactivate()
    {
        isActive = false;
    }

    public void ResetFromSegment(int segmentIndex)
    {
        for (int i = 0; i < trafficSegments.Count; i++)
        {
            TrafficPatternController segment = trafficSegments[i];

            if (segment == null)
            {
                continue;
            }

            completedStepsBySegment[segment] =
                i < segmentIndex
                    ? segment.TotalSteps
                    : i == segmentIndex && segment.IsRunning
                        ? segment.CompletedSteps
                        : 0;
        }

        UpdateHUD();
    }

    private void OnSegmentProgressChanged(
        TrafficPatternController segment,
        int completedSteps,
        int totalSteps)
    {
        if (!isActive ||
            !completedStepsBySegment.ContainsKey(segment))
        {
            return;
        }

        completedStepsBySegment[segment] =
            completedSteps;

        UpdateHUD();
    }

    private void UpdateHUD()
    {
        if (!isActive)
        {
            return;
        }

        int totalSteps = 0;
        int completedSteps = 0;

        foreach (TrafficPatternController segment in trafficSegments)
        {
            if (segment == null)
            {
                continue;
            }

            totalSteps += segment.TotalSteps;
            completedSteps += completedStepsBySegment[segment];
        }

        float progress =
            totalSteps > 0
                ? (float)completedSteps / totalSteps
                : 0f;

        levelHUD.SetProgress(progress);
    }

    public IEnumerator PlayNextLevelIntro(int nextLevelNumber)
    {
        if (isActive)
        {
            yield return levelHUD.PlayNextLevelIntro(nextLevelNumber);
        }
    }

    #endregion
}
