using UnityEngine;

namespace TaskSystem
{
    public abstract class ActivatableMonoBehaviour : MonoBehaviour, IActivatable
    {
        public virtual void Activate()
        {
        }

        public virtual void Deactivate()
        {
        }
    }
}