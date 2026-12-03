using TaskSystem;
using UnityEngine;
using UnityEngine.Events;

namespace BigDreamLab
{
    public class ActivatableEvents : ActivatableMonoBehaviour
    {
        [SerializeField] private UnityEvent activated;
        [SerializeField] private UnityEvent deactivated;

        public override void Activate()
        {
            activated?.Invoke();
        }

        public override void Deactivate()
        {
            deactivated?.Invoke();
        }
    }
}