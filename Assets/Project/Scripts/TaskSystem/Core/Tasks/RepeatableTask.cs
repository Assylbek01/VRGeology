using Cysharp.Threading.Tasks;
using TaskSystem;
using UnityEngine;

namespace Kraken
{
    public class RepeatableTask : MonoBehaviourTask
    {
        [SerializeField] private MonoBehaviourTask _task;
        [SerializeField] private int _repeatsCount;

        public override async UniTask Execute()
        {
            for (int i = 0; i < _repeatsCount; i++)
            {
                _task.BeforeStart();
                await _task.Execute();
                _task.CompleteTask();
                Debug.Log("Counted " + i);
            }
        }
    }
}
