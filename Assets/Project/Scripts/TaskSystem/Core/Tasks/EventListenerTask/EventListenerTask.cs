using UnityEngine;
using Cysharp.Threading.Tasks;

namespace TaskSystem
{
    public partial class EventListenerTask : MonoBehaviourTask
    {
        [field: SerializeField] public string TargetEventName { get; private set; }
        [field: SerializeField] public MonoBehaviour TargetObject { get; private set; }
        [field: SerializeField] public bool IsRaised { get; private set; }

        public override void BeforeStart()
        {
            base.BeforeStart();
            Subscribe();
            IsRaised = false;
        }

        public override async UniTask Execute()
        {
            await UniTask.WaitUntil(() => IsRaised);
        }

        public override void CompleteTask()
        {
            Unsubscribe();
            base.CompleteTask();
        }

        private void OnEventRaised()
        {
            IsRaised = true;
        }
    }
}
