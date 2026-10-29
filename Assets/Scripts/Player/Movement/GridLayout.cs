using UnityEngine;

public class GridLayout : MonoBehaviour
{
    #region Grid Positions

    [Header("Grid Positions")]
    [SerializeField]
    private Transform topLeft;

    [SerializeField]
    private Transform topRight;

    [SerializeField]
    private Transform bottomLeft;

    [SerializeField]
    private Transform bottomRight;

    #endregion


    #region Getters

    public Transform TopLeft => topLeft;
    public Transform TopRight => topRight;
    public Transform BottomLeft => bottomLeft;
    public Transform BottomRight => bottomRight;

    #endregion


    #region Grid

    public Transform[] GetCells()
    {
        return new Transform[]
        {
            topLeft,
            topRight,
            bottomLeft,
            bottomRight
        };
    }

    #endregion
}