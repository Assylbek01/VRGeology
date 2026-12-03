using UnityEngine;
using Cysharp.Threading.Tasks;
using System;


namespace TaskSystem
{
    public class TransformMatchListenerTask : MonoBehaviourTask
    {
        public bool DoesMatch { get; private set; }

        [SerializeField] private Transform trA;
        [SerializeField] private Transform trB;
        [SerializeField] private float allowedPositionDifference;
        [SerializeField] private float allowedRotationDifference;
        [SerializeField] private float validationDuration = 1f;
        private bool lastDoesMatch = false;
        public event Action OnMatchFound;
        public event Action OnMatchLost;

        private void Update()
        {
            var positionDifference = Vector3.Distance(trA.position, trB.position);
            var doesMatchPos = positionDifference <= allowedPositionDifference;

            var rotationDifference = Quaternion.Angle(trA.rotation, trB.rotation);
            var doesMatchRot = rotationDifference <= allowedRotationDifference;

            DoesMatch = doesMatchPos && doesMatchRot;

            if (lastDoesMatch != DoesMatch)
            {
                lastDoesMatch = DoesMatch;

                if (lastDoesMatch)
                    OnMatchFound?.Invoke();
                else
                    OnMatchLost?.Invoke();
            }
        }

        public override async UniTask Execute()
        {
            float heldTime = 0f;

            while (heldTime < validationDuration)
            {
                if (DoesMatch)
                    heldTime += Time.deltaTime;
                else
                    heldTime = 0f;

                await UniTask.Yield();
            }
        }
    }
}