using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(
    fileName = "PlayerStats",
    menuName = "Stats/Player"
)]
public class PlayerStats : ScriptableObject
{
    #region Grid Movement

    [FormerlySerializedAs("moveSpeed")]
    [SerializeField]
    private float gridMoveSpeed = 5f;

    #endregion
    

    #region Transition Movement

    [SerializeField]
    private float transitionForwardSpeed = 5f;

    [SerializeField]
    private float transitionLaneOffset = 1.5f;

    [SerializeField]
    private float transitionLaneChangeSpeed = 7f;

    #endregion


    #region Jump

    [SerializeField]
    private float jumpHeight = 1.5f;

    [SerializeField]
    private float jumpDuration = 0.8f;

    #endregion


    #region Lives

    [Min(1)]
    [SerializeField]
    private int maxLives = 3;

    #endregion


    #region Getters

    public float GridMoveSpeed => gridMoveSpeed;
    public float TransitionForwardSpeed => transitionForwardSpeed;
    public float TransitionLaneOffset => transitionLaneOffset;
    public float TransitionLaneChangeSpeed => transitionLaneChangeSpeed;
    public float JumpHeight => jumpHeight;
    public float JumpDuration => jumpDuration;
    public int MaxLives => maxLives;

    #endregion
}