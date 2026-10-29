using UnityEngine;

public class StageDefinition : MonoBehaviour
{
    #region Properties

    [Header("Stage")]
    [SerializeField]
    private StageType stageType;

    [SerializeField]
    private GameplayState gameplayState;

    [SerializeField]
    private bool completesLevel;

    [Header("Traffic")]
    [SerializeField]
    private TrafficPatternController traffic;

    [SerializeField]
    private GameObject destroyZones;

    [Header("Movement")]
    [SerializeField]
    private GridLayout gridLayout;

    [SerializeField]
    private TransitionRoute transitionRoute;

    [Header("Camera")]
    [SerializeField]
    private GameObject stageCamera;

    [Header("Progress")]
    [SerializeField]
    private LevelProgressController levelProgress;

    [SerializeField]
    private int progressSegmentIndex;

    #endregion


    #region Getters

    public StageType Type => stageType;
    public GameplayState GameplayState => gameplayState;
    public bool CompletesLevel => completesLevel;

    public TrafficPatternController Traffic => traffic;
    public GameObject DestroyZones => destroyZones;

    public GridLayout GridLayout => gridLayout;
    public TransitionRoute Route => transitionRoute;

    public GameObject Camera => stageCamera;

    public LevelProgressController LevelProgress =>
        levelProgress;

    public int ProgressSegmentIndex =>
        progressSegmentIndex;

    #endregion
}