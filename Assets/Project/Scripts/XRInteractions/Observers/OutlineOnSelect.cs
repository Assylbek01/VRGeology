using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace BigDreamLab
{
    public enum OutlineOnSelectMode
    {
        OnSelectEnter,
        OnSelectExit
    }

    public class OutlineOnSelect : InteractableObserver
    {
        [SerializeField] private Outline outline;

        [FormerlySerializedAs("outlineOn")][SerializeField] private OutlineOnSelectMode outlineMode;

        private void Awake()
        {
            interactable = GetComponent<XRBaseInteractable>();
        }

        protected override void OnFirstSelectEntered(SelectEnterEventArgs arg0)
        {
            if (outlineMode == OutlineOnSelectMode.OnSelectEnter)
                outline.enabled = true;
            else
                outline.enabled = false;
        }

        protected override void OnLastSelectExited(SelectExitEventArgs arg0)
        {
            if (outlineMode == OutlineOnSelectMode.OnSelectExit)
                outline.enabled = true;
            else
                outline.enabled = false;
        }
    }
}