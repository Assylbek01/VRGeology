using System;
using TMPro;
using UnityEngine;

public class Keyboard : MonoBehaviour
{
    [SerializeField]private TextMeshProUGUI targetTMP;

    public event Action ValueChanged;

    [field: SerializeField] public bool Enable { get; set; } = false;
    public void AddSymbol(string symbol)
    {
        if (targetTMP != null && Enable && targetTMP.text == "|")
            targetTMP.SetText("");

        if(targetTMP != null && Enable)
            targetTMP.SetText(targetTMP.text + symbol);

        ValueChanged?.Invoke();
    }

    public void Backspace()
    {
        if (targetTMP != null && targetTMP.text != "" && targetTMP.text != "|" && Enable)
            targetTMP.SetText(targetTMP.text.Substring(0, targetTMP.text.Length - 1));

        ValueChanged?.Invoke();
    }
}
