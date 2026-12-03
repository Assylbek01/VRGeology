using BigDreamLab.LocalizationSystem;
using System;
using Unity.VRTemplate;
using UnityEngine;
using UnityEngine.Localization;

namespace BigDreamLab
{
    public class CalloutsController : MonoBehaviour
    {
        [field: SerializeField] public CalloutObjects Grab { get; private set; }
        [field: SerializeField] public CalloutObjects Trigger { get; private set; }
        [field: SerializeField] public CalloutObjects Primary { get; private set; }
        [field: SerializeField] public CalloutObjects Menu { get; private set; }
        [field: SerializeField] public CalloutObjects Stick { get; private set; }
    }

    [Serializable]
    public class CalloutObjects
    {
        [SerializeField] private Callout _callout;
        [SerializeField] private Outline _outline;
        [SerializeField] private LocalizableText _textDisplay;
        public void ShowCallout(LocalizedString localizedString)
        {
            _textDisplay.SetString(localizedString);
            ShowCallout();
        }

        public void ShowCallout()
        {
            _callout.GazeHoverStart();
            _outline.enabled = true;
        }

        public void HideCallout()
        {
            _callout.GazeHoverEnd();
            _outline.enabled = false;
        }
    }
}