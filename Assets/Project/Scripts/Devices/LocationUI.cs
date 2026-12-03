using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LocationUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [field: SerializeField] public Vector2 coordinates { get; private set; }
    [SerializeField] private Image circle;
    [SerializeField] private Image check;
    public Action<LocationUI> OnSelected;
    private bool isSelected = false;

    private void Start()
    {
        circle.color = new Color(0, 0, 0, 0);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isSelected)
            circle.color = Color.white;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isSelected)
            circle.color = new Color(0, 0, 0, 0);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        circle.color = Color.green;
        check.color = Color.green;
        isSelected = true;

        OnSelected?.Invoke(this);
    }

}
