using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonSoundTrigger :
    MonoBehaviour,
    IPointerDownHandler,
    IPointerEnterHandler
{
    #region Pointer Events

    public void OnPointerDown(
        PointerEventData eventData)
    {
        ActionsManager.Instance?.ButtonClicked();
    }

    public void OnPointerEnter(
        PointerEventData eventData)
    {
        ActionsManager.Instance?.ButtonHovered();
    }

    #endregion
}