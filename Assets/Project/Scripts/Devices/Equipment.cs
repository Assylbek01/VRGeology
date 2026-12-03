using UnityEngine;

namespace BigDreamLab
{
    public class Equipment : MonoBehaviour
    {
        [SerializeField] private Transform cameraTr;
        private Vector3 offset;
        private Transform tr;
        private float rotationDamping = 20f;
        private float moveSpeed = 1f;

        private Quaternion initialRotation;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!cameraTr && Camera.main)
                cameraTr = Camera.main.transform;
        }
#endif

        private void Awake()
        {
            tr = transform;
            offset = cameraTr.InverseTransformPoint(tr.position);

            initialRotation = Quaternion.Inverse(cameraTr.rotation) * tr.rotation;
        }

        private void Update()
        {
            Vector3 cameraForwardXZ = cameraTr.forward;
            cameraForwardXZ.y = 0;
            cameraForwardXZ.Normalize();

            Vector3 targetPos = cameraTr.position + Quaternion.LookRotation(cameraForwardXZ) * offset;
            float distance = (tr.position - targetPos).magnitude;

            if (distance > 2)
                tr.position = targetPos;
            else
                tr.position = Vector3.MoveTowards(tr.position, targetPos, moveSpeed * Time.deltaTime);

            Quaternion cameraYRotation = Quaternion.LookRotation(cameraForwardXZ);

            Quaternion targetRotation = cameraYRotation * initialRotation;

            tr.rotation = Quaternion.Slerp(tr.rotation, targetRotation, Time.deltaTime * rotationDamping);
        }


    }
}
