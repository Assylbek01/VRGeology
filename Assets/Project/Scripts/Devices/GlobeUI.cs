using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class GlobeUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerMoveHandler
{
    [SerializeField] private Camera globeCamera;
    [SerializeField] private RectTransform markerContainer;
    [SerializeField] private EarthMarker uiMarkerPrefab;
    [SerializeField] private Transform[] globePoints;
    [SerializeField] private Transform globeTr;
    [SerializeField] private float rotationSpeed = 0.2f;
    private EarthMarker[] uiMarkers;
    public event Action OnMarkerSelected;

    private Vector2 previousPos;
    private bool isDragging = false;
    private int activePointerId = -1;

    private void Start()
    {
        uiMarkers = new EarthMarker[globePoints.Length];
        for (int i = 0; i < globePoints.Length; i++)
        {
            var marker = Instantiate(uiMarkerPrefab, markerContainer);
            marker.OnMarkerSelected += MarkerSelected;
            uiMarkers[i] = marker;
        }
    }

    private void Update()
    {
        for (int i = 0; i < globePoints.Length; i++)
        {
            Transform point = globePoints[i];
            Vector3 pointWorld = point.position;

            Vector3 screenPos = globeCamera.WorldToScreenPoint(pointWorld);
            uiMarkers[i].rectTransform.anchoredPosition = screenPos;

            Vector3 dir = (pointWorld - globeCamera.transform.position).normalized;
            float distance = (globeCamera.transform.position - pointWorld).magnitude - 0.1f;
            if (Physics.Raycast(globeCamera.transform.position, dir, out RaycastHit hit, distance))
            {
                uiMarkers[i].gameObject.SetActive(false);
            }
            else
                uiMarkers[i].gameObject.SetActive(true);
        }
    }

    private void MarkerSelected(EarthMarker selectedMarker)
    {
        OnMarkerSelected?.Invoke();
    }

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

        globeTr.Rotate(Vector3.up, -delta.x * rotationSpeed, Space.World);

        globeTr.Rotate(Vector3.right, delta.y * rotationSpeed, Space.World);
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
