using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

namespace TaskSystem
{
      public class MultipleTask : MonoBehaviourTask
    {
        [SerializeField] private List<MonoBehaviourTask> _subTasks;
        [SerializeField] private ExecuteTasksMode _executeTasksMode;
        
        public enum ExecuteTasksMode
        {
            WaitForAll,
            WaitForAny
        }

        public override void BeforeStart()
        {
            base.BeforeStart();

            anyIsComplete = false;

            foreach (MonoBehaviourTask task in _subTasks)
                task.BeforeStart();
        }
        
        public override async UniTask Execute()
        {
            switch(_executeTasksMode)
            {
                case ExecuteTasksMode.WaitForAll:
                    await WaitForAllCompleted();
                    break;
                case ExecuteTasksMode.WaitForAny:
                    await WaitForAnyCompleted();
                    break;
            };
        }

        public override void CompleteTask()
        {
            foreach (MonoBehaviourTask task in _subTasks)
                task.CompleteTask();

            base.CompleteTask();
        }

        private async UniTask WaitForAllCompleted()
        {
            UniTask[] subTasks = new UniTask[_subTasks.Count];
            for(int i = 0; i < _subTasks.Count; i++)
            {
                subTasks[i] = TaskWorkerForAll(_subTasks[i]);
            }

            await UniTask.WhenAll(subTasks);
        }

        private async UniTask WaitForAnyCompleted()
        {
            UniTask[] subTasks = new UniTask[_subTasks.Count];

            for (int i = 0; i < _subTasks.Count; i++)
                subTasks[i] = TaskWorkerForAny(_subTasks[i]);

            Debug.Log("waiting");
            
            await UniTask.WhenAny(subTasks);
            
            Debug.Log("Complete");
        }
        
        private async UniTask TaskWorkerForAll(MonoBehaviourTask task)
        {
            await task.Execute();
            task.CompleteTask();
        }
        
        private bool anyIsComplete = false;
        private async UniTask TaskWorkerForAny(MonoBehaviourTask task)
        {
            var execution = task.Execute();
            while (execution.Status != UniTaskStatus.Succeeded || anyIsComplete)
            {
                await UniTask.NextFrame();
            }

            anyIsComplete = true;
            task.CompleteTask();
        }
    }
}