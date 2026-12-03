using BigDreamLab;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class UIPlug : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    public Transform originalParent;
    private Vector3 originalPosition;
    private Transform currentParent;

    private UISocket lastSocket = null;
    private bool isSelected = false;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!rectTransform)
            rectTransform = GetComponent<RectTransform>();
        if (!canvasGroup)
            canvasGroup = GetComponent<CanvasGroup>();
    }
#endif

    private void Awake()
    {
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        originalPosition = rectTransform.localPosition;
        originalParent = transform.parent;
        currentParent = originalParent;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isSelected)
            return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform.parent.GetComponent<RectTransform>(),
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint
        );

        rectTransform.localPosition = localPoint;

        GameObject newHoveredObject = eventData.pointerEnter;
        if (newHoveredObject)
        {
            Canvas newCanvas = newHoveredObject.GetComponentInParent<Canvas>();
            if (newCanvas && newCanvas.transform != currentParent)
            {
                currentParent = newCanvas.transform;
                transform.SetParent(currentParent);
                transform.rotation = currentParent.rotation;
            }
            else if (newHoveredObject && newHoveredObject.TryGetComponent(out UISocket newSocket))
            {
                lastSocket = newSocket;
            }
            else if (newHoveredObject && lastSocket && !newHoveredObject.transform.IsChildOf(lastSocket.transform))
                lastSocket = null;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (lastSocket)
        {
            if (lastSocket.IsPlugValid(this))
            {
                lastSocket.Select(this);
                isSelected = true;
                return;
            }
            else
                lastSocket = null;
        }

        currentParent = originalParent;
        transform.SetParent(currentParent);
        transform.rotation = currentParent.rotation;
        transform.localPosition = originalPosition;

        canvasGroup.blocksRaycasts = true;
    }
}
