using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

namespace BigDreamLab
{
    public class InteractableEvents : InteractableObserver
    {
        [SerializeField] private UnityEvent selected;
        [SerializeField] private UnityEvent deselected;

        protected override void OnFirstSelectEntered(SelectEnterEventArgs args)
        {
            selected?.Invoke();
        }

        protected override void OnLastSelectExited(SelectExitEventArgs args)
        {
            deselected?.Invoke();
        }
    }
}