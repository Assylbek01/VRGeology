using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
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
        [Tooltip("Для TriggerEnter: засчитать сразу, если ожидаемый объект уже в зоне на старте задачи")]
        [SerializeField] private bool _completeIfAlreadyInside;

        private readonly HashSet<Collider> _inside = new HashSet<Collider>();

        private bool isTriggered;
        private bool isTaskStarted;

        public override void BeforeStart()
        {
            base.BeforeStart();
            isTriggered = false;
            isTaskStarted = true;

            if (_completeIfAlreadyInside && _triggerZoneTaskMode == TriggerZoneTaskMode.TriggerEnter)
            {
                _inside.RemoveWhere(c => !c || !c.enabled || !c.gameObject.activeInHierarchy);
                if (_inside.Count > 0) isTriggered = true;
            }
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
            if (IsExpectedCollider(other)) _inside.Add(other);
            if (!isTaskStarted) return;

            if (_triggerZoneTaskMode != TriggerZoneTaskMode.TriggerEnter) return;
            if (IsExpectedCollider(other)) isTriggered = true;
        }

        private void OnTriggerExit(Collider other)
        {
            _inside.Remove(other);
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
