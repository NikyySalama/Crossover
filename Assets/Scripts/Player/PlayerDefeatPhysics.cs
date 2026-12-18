using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(GridMovement))]
[RequireComponent(typeof(TransitionMovement))]
[RequireComponent(typeof(Player))]
public class PlayerDefeatPhysics : MonoBehaviour
{
    [Header("Physics Layer")]
    [SerializeField]
    private string defeatLayerName = "DefeatedPlayer";

    private Rigidbody rb;
    private Player player;
    private GridMovement gridMovement;
    private TransitionMovement transitionMovement;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        player = GetComponent<Player>();
        gridMovement = GetComponent<GridMovement>();
        transitionMovement = GetComponent<TransitionMovement>();
    }

    public void Play(Vector3 impactDirection)
    {
        PrepareDefeat();

        impactDirection.y = 0f;
        if (impactDirection.sqrMagnitude < 0.001f) impactDirection = -transform.forward;
        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.useGravity = true;
        rb.AddForce(Vector3.up * player.Stats.DefeatUpwardImpulse +
            impactDirection.normalized * player.Stats.DefeatHorizontalImpulse, ForceMode.Impulse);
    }

    private void PrepareDefeat()
    {
        gridMovement.enabled = false;
        transitionMovement.enabled = false;

        int defeatLayer = LayerMask.NameToLayer(defeatLayerName);
        foreach (Collider playerCollider in GetComponentsInChildren<Collider>())
        {
            playerCollider.gameObject.layer = defeatLayer;
        }

    }

    public void PlayTornado(Vector3 center, Vector3 travelDirection)
    {
        PrepareDefeat();
        StartCoroutine(TornadoFlight(center, travelDirection));
    }

    private IEnumerator TornadoFlight(Vector3 center, Vector3 travelDirection)
    {
        Vector3 start = rb.position;
        rb.isKinematic = true;
        float elapsed = 0f;
        while (elapsed < 1.1f)
        {
            float progress = elapsed / 1.1f;
            float angle = progress * Mathf.PI * 5f;
            Vector3 orbit = center + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * Mathf.Lerp(.25f,.7f,progress);
            Vector3 position = Vector3.Lerp(start, orbit, Mathf.Clamp01(progress * 5f));
            position.y = start.y + progress * 3.3f;
            rb.MovePosition(position);
            rb.MoveRotation(Quaternion.Euler(progress * 45f, angle * Mathf.Rad2Deg, progress * 30f));
            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
        FitTornadoLandingCollider();
        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.None;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.solverIterations = 12;
        rb.solverVelocityIterations = 4;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.useGravity = true;
        rb.AddForce(
            Vector3.up * player.Stats.DefeatUpwardImpulse * .6f +
            travelDirection.normalized * player.Stats.DefeatHorizontalImpulse * 1.4f,
            ForceMode.Impulse
        );
        rb.angularVelocity = new Vector3(2f,5f,3f);
    }

    private void FitTornadoLandingCollider()
    {
        // The defeat animation bends the model outside the upright gameplay
        // capsule. Freeze that pose and fit its full volume before tumbling.
        foreach (var animator in GetComponentsInChildren<Animator>()) animator.enabled = false;
        var bounds = new Bounds();
        bool initialized = false;
        foreach (var filter in GetComponentsInChildren<MeshFilter>())
            if (filter.sharedMesh != null)
                EncapsulateVisualBounds(ref bounds, ref initialized, filter.sharedMesh.bounds, filter.transform);
        var posed = new Mesh();
        foreach (var renderer in GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            // Compensate the imported renderer's scale before transforming
            // the snapshot back into the player's collider space.
            renderer.BakeMesh(posed, true);
            posed.RecalculateBounds();
            EncapsulateVisualBounds(ref bounds, ref initialized, posed.bounds, renderer.transform);
        }
        Destroy(posed);
        if (!initialized) return;
        foreach (var collider in GetComponentsInChildren<Collider>()) collider.enabled = false;
        var landing = gameObject.AddComponent<BoxCollider>();
        landing.center = bounds.center;
        landing.size = bounds.size + Vector3.one * .04f;
        landing.contactOffset = .015f;
        rb.ResetCenterOfMass();
        rb.ResetInertiaTensor();
    }

    private void EncapsulateVisualBounds(ref Bounds bounds, ref bool initialized, Bounds visualBounds, Transform visual)
    {
        for (int i = 0; i < 8; i++)
        {
            var signs = new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1);
            Vector3 corner = visualBounds.center + Vector3.Scale(visualBounds.extents, signs);
            Vector3 local = transform.InverseTransformPoint(visual.TransformPoint(corner));
            if (!initialized) { bounds = new Bounds(local, Vector3.zero); initialized = true; }
            else bounds.Encapsulate(local);
        }
    }
}
