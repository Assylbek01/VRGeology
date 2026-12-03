using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

namespace TaskSystem
{
    public enum TriggerZoneTaskMode
    {
        TriggerEnter,
        TriggerExit
    }

    public class TriggerZoneTask : MonoBehaviourTask
    {
        [SerializeField] private Collider[] _expectedColliders;
        [SerializeField] private TriggerZoneTaskMode _triggerZoneTaskMode;

        private bool isTriggered;
        private bool isTaskStarted;

        public override void BeforeStart()
        {
            base.BeforeStart();
            isTriggered = false;
            isTaskStarted = true;
        }

        public override async UniTask Execute()
        {
            await UniTask.WaitUntil(() => isTriggered);
        }

        public override void CompleteTask()
        {
            isTaskStarted = false;
            base.CompleteTask();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!isTaskStarted) return;

            if (_triggerZoneTaskMode != TriggerZoneTaskMode.TriggerEnter) return;
            if (IsExpectedCollider(other)) isTriggered = true;
        }

        private void OnTriggerExit(Collider other)
        {
            if (!isTaskStarted) return;

            if (_triggerZoneTaskMode != TriggerZoneTaskMode.TriggerExit) return;

            if (IsExpectedCollider(other)) isTriggered = true;
        }

        private bool IsExpectedCollider(Collider collider)
        {
            return _expectedColliders.Length == 0 || Array.IndexOf(_expectedColliders, collider) != -1;
        }
    }
}
