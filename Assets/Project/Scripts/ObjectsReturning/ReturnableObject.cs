using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace BigDreamLab
{
    public class ReturnableObject : MonoBehaviour
    {
        [SerializeField] private ReturnableObjectConfig _config;

        private Transform _tr;
        private Rigidbody _rb;

        private Vector3 _initialPosition;
        private Quaternion _initialRotation;

        private XRGrabInteractable _interactable;

        private void Awake()
        {
            _tr = transform;
            _rb = GetComponent<Rigidbody>();
            _initialPosition = transform.position;
            _initialRotation = transform.rotation;

            _interactable = GetComponent<XRGrabInteractable>();
        }

        private void FixedUpdate()
        {
            if (_interactable && _interactable.isSelected) return;

            if (_tr.position.y <= _config.ReturnHeight) ReturnToInitialPose();
            else if (Vector3.Distance(_tr.position, _initialPosition) >= _config.ReturnDistance) ReturnToInitialPose();
        }

        public void ReturnToInitialPose()
        {
            _tr.position = _initialPosition;
            _tr.rotation = _initialRotation;
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }
    }
}