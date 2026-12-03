using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace BigDreamLab
{
    public enum InteractableActionType
    {
        None,
        Enable,
        Disable
    }

    [Serializable]
    public struct InteractableObject
    {
        [field: SerializeField] public UnityEngine.Object component { get; private set; }
        [field: SerializeField] public InteractableActionType OnSelected { get; private set; }
        [field: SerializeField] public InteractableActionType OnDeselected { get; private set; }
        [field: SerializeField] public InteractableActionType OnActivated { get; private set; }
        [field: SerializeField] public InteractableActionType OnDeactivated { get; private set; }

        public void Select()
        {
            if (OnSelected == InteractableActionType.Enable)
                SetValue(true);
            else if (OnSelected == InteractableActionType.Disable)
                SetValue(false);
        }

        public void Deselect()
        {
            if (OnDeselected == InteractableActionType.Enable)
                SetValue(true);
            else if (OnDeselected == InteractableActionType.Disable)
                SetValue(false);
        }

        public void Activate()
        {
            if (OnActivated == InteractableActionType.Enable)
                SetValue(true);
            else if (OnActivated == InteractableActionType.Disable)
                SetValue(false);
        }

        public void Deactivate()
        {
            if (OnDeactivated == InteractableActionType.Enable)
                SetValue(true);
            else if (OnDeactivated == InteractableActionType.Disable)
                SetValue(false);
        }

        public void SetValue(bool value)
        {
            if (component is Behaviour behaviour)
                behaviour.enabled = value;
            else if (component is Collider coll)
                coll.enabled = value;
            else if (component is Renderer renderer)
                renderer.enabled = value;
            else if (component is GameObject go)
                go.SetActive(value);
            else if (component is Rigidbody rb)
                rb.isKinematic = value;
            else
                Debug.LogError("Not Implemented activatableType");
        }
    }

    [RequireComponent(typeof(XRGrabInteractable))]
    public class InteractableObjects : InteractableObserver
    {
        [SerializeField] private InteractableObject[] _targetComponents;

        protected override void OnFirstSelectEntered(SelectEnterEventArgs arg0)
        {
            foreach (var targetObj in _targetComponents)
                targetObj.Select();
        }

        protected override void OnLastSelectExited(SelectExitEventArgs args)
        {
            foreach (var targetObj in _targetComponents)
                targetObj.Deselect();
        }

        protected override void OnActivated(ActivateEventArgs arg0)
        {
            foreach (var targetObj in _targetComponents)
                targetObj.Activate();
        }

        protected override void OnDeactivated(DeactivateEventArgs arg0)
        {
            foreach (var targetObj in _targetComponents)
                targetObj.Deactivate();
        }
    }

}