using System;
using System.Collections.Generic;
using UnityEngine;

public class UISocket : MonoBehaviour
{
    [SerializeField] private List<UIPlug> validPlugs;
    private UIPlug selectedPlug = null;
    public event Action<UISocket> OnSelected;

    public void Select(UIPlug newPlug)
    {
        if (!selectedPlug)
        {
            selectedPlug = newPlug;
            selectedPlug.transform.SetParent(transform);
            selectedPlug.transform.position = transform.position;
            OnSelected?.Invoke(this);
        }
    }

    public bool IsPlugValid(UIPlug plug)
    {
        return validPlugs.Contains(plug);
    }
}
