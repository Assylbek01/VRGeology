using TaskSystem;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace BigDreamLab
{
    /// <summary>
    /// По завершении задачи крепит предмет к точке на теле игрока (например, полевую сумку к поясу):
    /// выпускает его из руки, делает кинематическим и переносит в якорь.
    /// </summary>
    public class AttachToAnchorActivatable : ActivatableMonoBehaviour
    {
        [SerializeField] private XRBaseInteractable _interactable;
        [SerializeField] private Transform _anchor;
        [SerializeField] private bool _keepGrabbable;

        public override void Deactivate() => Attach();

        public void Attach()
        {
            if (!_anchor) return;

            var target = _interactable ? _interactable.transform : transform;

            if (_interactable && !_keepGrabbable)
                _interactable.enabled = false; // XRI сам отпускает предмет из руки

            if (target.TryGetComponent(out Rigidbody body))
            {
                body.isKinematic = true;
                body.useGravity = false;
            }

            target.SetParent(_anchor, false);
            target.localPosition = Vector3.zero;
            target.localRotation = Quaternion.identity;
        }

        private void OnValidate()
        {
            if (!_interactable) _interactable = GetComponent<XRBaseInteractable>();
        }
    }
}
