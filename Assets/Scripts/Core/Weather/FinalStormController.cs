using System.Collections;
using UnityEngine;

public class FinalStormController : MonoBehaviour
{
    public enum GustKind
    {
        LeavesOnly,
        Tree
    }

    [SerializeField]
    private GridLayout intersection;
    [SerializeField]
    private WindTreeController gust;
    [SerializeField]
    private TornadoHazard tornadoPrefab;
    [SerializeField]
    private Mesh warningMesh;
    [SerializeField]
    private Material warningMaterial;
    [SerializeField, Min(1f)]
    private float gustDuration = 5.8f;
    private readonly Transform[] warnings = new Transform[2];
    private static readonly GustKind[] Sequence =
    {
        GustKind.LeavesOnly,
        GustKind.Tree,
        GustKind.LeavesOnly,
        GustKind.Tree,
        GustKind.LeavesOnly,
        GustKind.Tree
    };
    private Transform[] cells;
    private Coroutine routine;
    private TornadoHazard tornado;
    private bool finished;
    public bool IsBusy { get; private set; }
    public bool IsTornadoActive => tornado != null && !tornado.IsCleared;
    public int WavesStarted { get; private set; }
    public int WavesCompleted { get; private set; }
    public GustKind CurrentGust { get; private set; }
    public Vector3 TornadoLaneCenter { get; private set; }
    public Vector3 TornadoDirection { get; private set; }
    public TornadoHazard ActiveTornado => tornado;

    private void Awake()
    {
        cells = intersection.GetCells();
        for (int i = 0; i < 2; i++)
        {
            var obj = new GameObject("TornadoLaneWarning" + i);
            obj.transform.SetParent(transform, false);
            obj.AddComponent<MeshFilter>().sharedMesh = warningMesh;
            var renderer = obj.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = warningMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            warnings[i] = obj.transform;
            obj.SetActive(false);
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

    public void BeginWave()
    {
        if (finished || IsBusy || GameSession.CurrentState != GameplayState.Level8)
        {
            return;
        }

        routine = StartCoroutine(PlayWave());
    }

    private IEnumerator PlayWave()
    {
        IsBusy = true;
        int wave = WavesStarted++;
        CurrentGust = Sequence[wave % Sequence.Length];
        var approach = (TreeApproach)(wave % 4);
        TornadoDirection = WindTreeController.DirectionFor((TreeApproach)((wave + 1) % 4));
        int lane = (wave / 2) % 2;
        int first = Mathf.Abs(TornadoDirection.x) > .5f ? lane * 2 : lane;
        int second = Mathf.Abs(TornadoDirection.x) > .5f ? first + 1 : first + 2;
        TornadoLaneCenter = (cells[first].position + cells[second].position) * .5f;
        warnings[0].position = cells[first].position + Vector3.up * .035f;
        warnings[1].position = cells[second].position + Vector3.up * .035f;
        foreach (var marker in warnings)
        {
            marker.gameObject.SetActive(false);
        }

        bool tree = CurrentGust == GustKind.Tree;
        gust.BeginGust(approach, tree);
        yield return new WaitForSeconds(gustDuration);
        gust.CancelGust();
        // Announce the arriving funnel, then retain the markings until it has
        // passed both threatened cells. There is no unmarked approach interval.
        foreach (var marker in warnings)
        {
            marker.gameObject.SetActive(true);
        }

        tornado = Instantiate(tornadoPrefab, TornadoLaneCenter - TornadoDirection * 9f, Quaternion.identity, transform);
        tornado.Initialize(TornadoDirection, 5.7f, 18f);
        float age = 0f;
        while (tornado != null && !tornado.IsCleared)
        {
            age += Time.deltaTime;
            bool approachingOrCrossing = Vector3.Dot(tornado.transform.position - TornadoLaneCenter, TornadoDirection) <= 1.25f;
            foreach (var marker in warnings)
            {
                marker.gameObject.SetActive(approachingOrCrossing);
                if (approachingOrCrossing)
                {
                    marker.Rotate(Vector3.up, 80f * Time.deltaTime, Space.Self);
                    marker.localScale = Vector3.one * (.82f + Mathf.Sin(age * 7f) * .04f);
                }
            }

            yield return null;
        }

        foreach (var marker in warnings)
        {
            marker.gameObject.SetActive(false);
        }

        IsBusy = false;
        WavesCompleted++;
        routine = null;
    }

    public void CancelWave()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }

        IsBusy = false;
        if (gust != null)
        {
            gust.CancelGust();
        }

        if (tornado != null)
        {
            tornado.Retire();
        }

        foreach (var marker in warnings)
        {
            if (marker != null)
            {
                marker.gameObject.SetActive(false);
            }
        }
    }

    private void Finish()
    {
        finished = true;
        CancelWave();
    }

    private void OnDisable() => CancelWave();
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
