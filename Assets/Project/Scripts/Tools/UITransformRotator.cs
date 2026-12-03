using UnityEngine;
using UnityEngine.EventSystems;

public class UITransformRotator : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerMoveHandler
{
    [SerializeField] private Transform target;
    [SerializeField] private float rotationSpeed = 0.2f;

    [Header("Rotation Constraints")]
    [SerializeField] private bool lockLocalXAxis = false;
    [SerializeField] private bool lockLocalYAxis = false;
    [SerializeField] private bool lockLocalZAxis = false;

    private Vector2 previousPos;
    private bool isDragging = false;
    private int activePointerId = -1;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isDragging)
        {
            isDragging = true;
            activePointerId = eventData.pointerId;
            previousPos = eventData.position;
        }
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (!isDragging || eventData.pointerId != activePointerId)
            return;

        Vector2 delta = eventData.position - previousPos;
        previousPos = eventData.position;

        // Apply rotation with constraints on local axes
        if (!lockLocalYAxis)
        {
            target.Rotate(target.up, -delta.x * rotationSpeed, Space.World);
        }

        if (!lockLocalXAxis)
        {
            target.Rotate(target.right, delta.y * rotationSpeed, Space.World);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId == activePointerId)
        {
            isDragging = false;
            activePointerId = -1;
        }
    }
}