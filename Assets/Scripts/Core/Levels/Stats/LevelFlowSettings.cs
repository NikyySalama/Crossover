
using UnityEngine;

[CreateAssetMenu(
    fileName = "LevelFlowSettings",
    menuName = "Stats/Level Flow"
)]
public class LevelFlowSettings : ScriptableObject
{
    #region Level Completion

    [Min(0f)]
    [SerializeField]
    private float levelCompleteDuration = 2f;

    [Min(0f)]
    [SerializeField]
    private float transitionTrafficLeadTime = 2f;

    #endregion


    #region Getters

    public float LevelCompleteDuration =>
        levelCompleteDuration;

    public float TransitionTrafficLeadTime => transitionTrafficLeadTime;

    #endregion
}
