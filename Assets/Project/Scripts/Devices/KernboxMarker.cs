using System;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class KernboxMarker : MonoBehaviour
{
    // [SerializeField] private LocalizedString squareString;
    // [SerializeField] private LocalizedString wellString;
    // [SerializeField] private LocalizedString kernString;
    // [SerializeField] private LocalizedString intervalString;
    // [SerializeField] private LocalizedString drilledString;
    // [SerializeField] private LocalizedString yieldString;
    [SerializeField] private KernboxLine[] lines;

    private void Start()
    {
        foreach (KernboxLine line in lines)
        {
            line.Initialize();
        }
    }

    [Serializable]
    public class KernboxLine
    {
        [SerializeField] private TextMeshProUGUI field;
        [SerializeField] private LocalizedString measure;
        [SerializeField] private XRSocketInteractor[] sockets;
        [SerializeField] private float floor;
        [SerializeField] private float ceil;
        int counter = 0;

        public void Initialize()
        {
            foreach (XRSocketInteractor socket in sockets)
            {
                socket.selectEntered.AddListener(OnSelectEnter);
            }
        }

        private void OnSelectEnter(SelectEnterEventArgs args)
        {
            counter++;

            if (counter == sockets.Length)
                field.text = $"{floor} - {ceil} {measure.GetLocalizedString()}";
        }
    }
}