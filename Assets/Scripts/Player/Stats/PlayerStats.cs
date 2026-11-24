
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

    [Min(0f)]
    [SerializeField]
    private float gridArrivalTolerance = 0.01f;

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

    [Min(0f)]
    [SerializeField]
    private float invulnerabilityDuration = 1.5f;

    [Min(0.01f)]
    [SerializeField]
    private float blinkInterval = 0.12f;

    #endregion


    #region Defeat

    [Min(0f)]
    [SerializeField]
    private float defeatUpwardImpulse = 3.4f;

    [Min(0f)]
    [SerializeField]
    private float defeatHorizontalImpulse = 1.2f;

    #endregion


    #region Getters

    public float GridMoveSpeed => gridMoveSpeed;
    public float GridArrivalTolerance => gridArrivalTolerance;
    public float TransitionForwardSpeed => transitionForwardSpeed;
    public float TransitionLaneOffset => transitionLaneOffset;
    public float TransitionLaneChangeSpeed => transitionLaneChangeSpeed;
    public float JumpHeight => jumpHeight;
    public float JumpDuration => jumpDuration;
    public int MaxLives => maxLives;
    public float InvulnerabilityDuration => invulnerabilityDuration;
    public float BlinkInterval => blinkInterval;
    public float DefeatUpwardImpulse => defeatUpwardImpulse;
    public float DefeatHorizontalImpulse => defeatHorizontalImpulse;

    #endregion
}
