using System;
using TaskSystem;
using UnityEngine;

namespace BigDreamLab
{
    public enum ActivatableActionType
    {
        None,
        Enable,
        Disable
    }

    [Serializable]
    public struct ActivatableObject
    {
        [field: SerializeField] public UnityEngine.Object component { get; private set; }
        [field: SerializeField] public ActivatableActionType OnActivate { get; private set; }
        [field: SerializeField] public ActivatableActionType OnDeactivate { get; private set; }

        public void Activate()
        {
            if(OnActivate == ActivatableActionType.Enable)
                SetValue(true);
            else if(OnActivate == ActivatableActionType.Disable)
                SetValue(false);
        }

        public void Deactivate()
        {
            if (OnDeactivate == ActivatableActionType.Enable)
                SetValue(true);
            else if (OnDeactivate == ActivatableActionType.Disable)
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
            else
                Debug.LogError("Not Implemented activatableType");
        }
    }

    public class ActivatableObjects : ActivatableMonoBehaviour
    {
        [SerializeField] private ActivatableObject[] _targetComponents;

        public override void Activate()
        {
            foreach (var targetObj in _targetComponents)
                targetObj.Activate();
        }

        public override void Deactivate()
        {
            foreach (var targetObj in _targetComponents)
                targetObj.Deactivate();
        }
    }
}