using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace BigDreamLab
{
    public enum OutlineOnHoverMode 
    { 
        OnHoverEnter,
        OnHoverExit,
    }

    public class OutlineOnHover : InteractableObserver
    {
        [SerializeField] private Outline outline;
        [SerializeField] private OutlineOnHoverMode outlineMode;

        protected override void OnHoverEnter(HoverEnterEventArgs args)
        {
            if (outlineMode == OutlineOnHoverMode.OnHoverEnter)
                outline.enabled = true;
            else
                outline.enabled = false;
        }

        protected override void OnHoverExited(HoverExitEventArgs arg0)
        {
            if (outlineMode == OutlineOnHoverMode.OnHoverExit)
                outline.enabled = true;
            else
                outline.enabled = false;
        }
    }
}