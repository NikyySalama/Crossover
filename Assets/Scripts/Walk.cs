using UnityEngine;

public class Walk : MonoBehaviour, IMovement
{
    #region Properties
    private Rigidbody rb;
    private Player player;

    public float Speed => player.Stats.WalkSpeed;

    #endregion

    #region Unity Methods

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        player = GetComponent<Player>();
    }

    #endregion

    #region Methods

    public void Move(Vector3 direction)
    {
        Vector3 movement = direction * Speed * Time.deltaTime;
        rb.MovePosition(rb.position + movement);
    }

    #endregion
}