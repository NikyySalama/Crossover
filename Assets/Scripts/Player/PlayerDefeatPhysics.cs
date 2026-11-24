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
        gridMovement.enabled = false;
        transitionMovement.enabled = false;

        int defeatLayer = LayerMask.NameToLayer(defeatLayerName);
        foreach (Collider playerCollider in GetComponentsInChildren<Collider>())
        {
            playerCollider.gameObject.layer = defeatLayer;
        }

        impactDirection.y = 0f;
        if (impactDirection.sqrMagnitude < 0.001f)
        {
            impactDirection = -transform.forward;
        }

        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.useGravity = true;
        rb.AddForce(
            Vector3.up * player.Stats.DefeatUpwardImpulse +
            impactDirection.normalized * player.Stats.DefeatHorizontalImpulse,
            ForceMode.Impulse
        );
    }
}
