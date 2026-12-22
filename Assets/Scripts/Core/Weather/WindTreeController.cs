using System.Collections;
using UnityEngine;

public class WindTreeController : MonoBehaviour
{
    [SerializeField]
    private GridLayout intersection;
    [SerializeField]
    private RollingTreeHazard treePrefab;
    [SerializeField]
    private ParticleSystem leaves;
    [SerializeField]
    private ParticleSystem foregroundLeaves;
    [SerializeField]
    private AudioSource wind;
    [SerializeField, Min(0.5f)]
    private float warningDuration = 2.2f;
    [SerializeField, Min(1f)]
    private float treeSpeed = 6.5f;
    [SerializeField, Min(6f)]
    private float approachDistance = 12f;
    [SerializeField]
    private GameplayState activeLevel = GameplayState.Level6;
    [SerializeField, Min(0f)]
    private float leafTrailDuration = 1.2f;
    private Vector3 center;
    private Vector3 direction;
    private float leafTime;
    private float leafBudget;
    private float foregroundBudget;
    private Coroutine gustRoutine;
    private bool finished;
    public bool IsWarning { get; private set; }
    public bool IsBusy { get; private set; }
    public RollingTreeHazard ActiveTree { get; private set; }

    private static readonly Color[] LeafColors =
    {
        new Color(0.43f, 0.6f, 0.13f),
        new Color(0.67f, 0.51f, 0.1f),
        new Color(0.54f, 0.29f, 0.07f),
        new Color(0.3f, 0.49f, 0.13f)
    };
    private void Awake()
    {
        foreach (Transform cell in intersection.GetCells())
        {
            center += cell.position * 0.25f;
        }

        leaves.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (foregroundLeaves != null)
        {
            foregroundLeaves.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    private void Start()
    {
        if (ActionsManager.Instance == null)
        {
            return;
        }

        ActionsManager.Instance.OnGameWon += Finish;
        ActionsManager.Instance.OnGameOver += Finish;
    }

    public void BeginGust(TreeApproach approach, bool withTree = true)
    {
        if (finished || IsBusy || GameSession.CurrentState != activeLevel)
        {
            return;
        }

        gustRoutine = StartCoroutine(PlayGust(approach, withTree));
    }

    public IEnumerator PlayGust(TreeApproach approach, bool withTree = true)
    {
        if (finished || GameSession.CurrentState != activeLevel)
        {
            yield break;
        }

        IsBusy = true;
        IsWarning = true;
        direction = DirectionFor(approach);
        leafTime = warningDuration + leafTrailDuration;
        leafBudget = 20f;
        foregroundBudget = 1f;
        leaves.Play();
        if (foregroundLeaves != null)
        {
            foregroundLeaves.Play();
        }

        wind.Stop();
        wind.Play();
        yield return new WaitForSeconds(warningDuration);
        if (finished || GameSession.CurrentState != activeLevel)
        {
            CancelGust();
            yield break;
        }

        IsWarning = false;
        if (withTree)
        {
            ActiveTree = Instantiate(treePrefab, center - direction * approachDistance + Vector3.up * treePrefab.Radius, Quaternion.LookRotation(Vector3.Cross(Vector3.up, direction), Vector3.up), transform);
            ActiveTree.Initialize(direction, treeSpeed, approachDistance * 2f);
            yield return new WaitUntil(() => ActiveTree == null || ActiveTree.IsCleared || finished);
        }
        else
        {
            yield return new WaitForSeconds(leafTrailDuration);
        }

        yield return new WaitForSeconds(0.65f);
        IsBusy = false;
        gustRoutine = null;
    }

    public static Vector3 DirectionFor(TreeApproach approach)
    {
        switch (approach)
        {
            case TreeApproach.FromEast:
                return Vector3.left;
            case TreeApproach.FromNorth:
                return Vector3.back;
            case TreeApproach.FromSouth:
                return Vector3.forward;
            default:
                return Vector3.right;
        }
    }

    private void LateUpdate()
    {
        if (Time.timeScale == 0f)
        {
            wind.Pause();
            return;
        }

        if (!finished && IsBusy && !wind.isPlaying && wind.time > 0f)
        {
            wind.UnPause();
        }

        if (leafTime <= 0f || finished)
        {
            return;
        }

        leafTime -= Time.deltaTime;
        leafBudget += Time.deltaTime * 48f;
        if (IsWarning && foregroundLeaves != null)
        {
            EmitForegroundLeaves();
        }

        while (leafBudget >= 1f)
        {
            leafBudget -= 1f;
            Vector3 position = center + new Vector3(Random.Range(-11f, 11f), Random.Range(0.45f, 3.8f), Random.Range(-10f, 10f));
            var particle = new ParticleSystem.EmitParams
            {
                position = position,
                velocity = direction * Random.Range(5.5f, 9f) + Vector3.up * Random.Range(-0.15f, 0.7f),
                startLifetime = Random.Range(2.3f, 4f),
                startSize = Random.Range(0.1f, 0.2f),
                startColor = LeafColors[Random.Range(0, LeafColors.Length)],
                rotation3D = new Vector3(Random.Range(0, 360f), Random.Range(0, 360f), Random.Range(0, 360f))
            };
            leaves.Emit(particle, 1);
        }
    }

    private void EmitForegroundLeaves()
    {
        Camera view = Camera.main;
        if (view == null)
        {
            return;
        }

        foregroundBudget += Time.deltaTime * 5f;
        Vector3 screenDirection = view.transform.right * Vector3.Dot(direction, view.transform.right) + view.transform.up * Vector3.Dot(direction, view.transform.up);
        screenDirection.Normalize();
        Vector3 across = Vector3.Cross(view.transform.forward, screenDirection).normalized;
        while (foregroundBudget >= 1f)
        {
            foregroundBudget -= 1f;
            float distance = Random.Range(1.8f, 3f);
            float halfHeight = view.orthographic ? view.orthographicSize : distance * Mathf.Tan(view.fieldOfView * Mathf.Deg2Rad * .5f);
            float halfWidth = halfHeight * view.aspect;
            float span = Mathf.Abs(Vector3.Dot(screenDirection, view.transform.right)) * halfWidth + Mathf.Abs(Vector3.Dot(screenDirection, view.transform.up)) * halfHeight + .5f;
            float speed = distance * Random.Range(2.8f, 3.7f);
            var particle = new ParticleSystem.EmitParams
            {
                position = view.transform.position + view.transform.forward * distance - screenDirection * span + across * Random.Range(-halfHeight * .85f, halfHeight * .85f),
                velocity = screenDirection * speed + across * Random.Range(-.4f, .4f),
                startLifetime = 2f * span / speed + .2f,
                startSize = Random.Range(.28f, .46f),
                startColor = LeafColors[Random.Range(0, LeafColors.Length)],
                rotation3D = view.transform.eulerAngles + new Vector3(Random.Range(-55f, 55f), Random.Range(-55f, 55f), Random.Range(0, 360f))
            };
            foregroundLeaves.Emit(particle, 1);
        }
    }

    public void CancelGust()
    {
        if (gustRoutine != null)
        {
            StopCoroutine(gustRoutine);
            gustRoutine = null;
        }

        IsBusy = false;
        IsWarning = false;
        leafTime = 0f;
        if (ActiveTree != null)
        {
            Destroy(ActiveTree.gameObject);
        }

        ActiveTree = null;
        if (leaves != null)
        {
            leaves.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        if (foregroundLeaves != null)
        {
            foregroundLeaves.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        if (wind != null)
        {
            wind.Stop();
        }
    }

    private void Finish()
    {
        finished = true;
        CancelGust();
    }

    private void OnDisable() => CancelGust();
    private void OnDestroy()
    {
        if (ActionsManager.Instance == null)
        {
            return;
        }

        ActionsManager.Instance.OnGameWon -= Finish;
        ActionsManager.Instance.OnGameOver -= Finish;
    }
}
