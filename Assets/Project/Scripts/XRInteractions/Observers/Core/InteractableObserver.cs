using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace BigDreamLab
{
    public abstract class InteractableObserver : MonoBehaviour
    {
        [SerializeField] protected XRBaseInteractable interactable;

        protected virtual void OnEnable()
        {
            interactable.hoverEntered.AddListener(OnHoverEnter);
            interactable.hoverExited.AddListener(OnHoverExited);
            interactable.firstSelectEntered.AddListener(OnFirstSelectEntered);
            interactable.selectEntered.AddListener(OnSelectEntered);
            interactable.selectExited.AddListener(OnSelectExited);
            interactable.lastSelectExited.AddListener(OnLastSelectExited);
            interactable.activated.AddListener(OnActivated);
            interactable.deactivated.AddListener(OnDeactivated);
        }

        protected virtual void OnDisable()
        {
            interactable.hoverEntered.RemoveListener(OnHoverEnter);
            interactable.hoverExited.RemoveListener(OnHoverExited);
            interactable.firstSelectEntered.RemoveListener(OnFirstSelectEntered);
            interactable.selectEntered.RemoveListener(OnSelectEntered);
            interactable.selectExited.RemoveListener(OnSelectExited);
            interactable.lastSelectExited.RemoveListener(OnLastSelectExited);
            interactable.activated.RemoveListener(OnActivated);
            interactable.deactivated.RemoveListener(OnDeactivated);
        }

        protected virtual void OnHoverEnter(HoverEnterEventArgs args) { }
        protected virtual void OnHoverExited(HoverExitEventArgs arg0) { }
        protected virtual void OnFirstSelectEntered(SelectEnterEventArgs arg0) { }
        protected virtual void OnSelectEntered(SelectEnterEventArgs arg0) { }
        protected virtual void OnSelectExited(SelectExitEventArgs arg0) { }
        protected virtual void OnLastSelectExited(SelectExitEventArgs arg0) { }
        protected virtual void OnDeactivated(DeactivateEventArgs arg0){}
        protected virtual void OnActivated(ActivateEventArgs arg0) {}

        private void OnValidate()
        {
            if (!interactable) interactable = GetComponent<XRBaseInteractable>();
        }
    }
}