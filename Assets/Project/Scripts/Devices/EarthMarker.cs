using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class EarthMarker : MonoBehaviour, IPointerClickHandler
{
    [field: SerializeField] public RectTransform rectTransform { get; private set; }
    public event Action<EarthMarker> OnMarkerSelected;

    public void OnPointerClick(PointerEventData eventData)
    {
        OnMarkerSelected?.Invoke(this);
    }
}
