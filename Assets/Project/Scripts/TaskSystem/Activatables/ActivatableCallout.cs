using TaskSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace BigDreamLab
{
    public enum CalloutType
    {
        Grab,
        Trigger,
        Primary,
        Menu,
        Stick
    }

    public class ActivatableCallout : ActivatableMonoBehaviour
    {
        [SerializeField] private CalloutsController _controller;
        [SerializeField] private LocalizedString _localizedString;
        [SerializeField] private CalloutType _type;

        public override void Activate() => GetCalloutObjects().ShowCallout(_localizedString);

        public override void Deactivate() => GetCalloutObjects().HideCallout();

        private CalloutObjects GetCalloutObjects()
        {
            switch (_type)
            {
                case CalloutType.Grab:
                    return _controller.Grab;
                case CalloutType.Trigger:
                    return _controller.Trigger;
                case CalloutType.Primary:
                    return _controller.Primary;
                case CalloutType.Menu:
                    return _controller.Menu;
                default:
                    return _controller.Stick;
            }
        }
    }
}