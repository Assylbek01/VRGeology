using BigDreamLab;
using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Zenject;

namespace TaskSystem
{
    public class TaskSystem : MonoBehaviour
    {
#if UNITY_EDITOR
        [field: SerializeField] public int StartTask { get; private set; } = 0;
#endif
        [field: SerializeField] public List<MonoBehaviourTask> Tasks { get; private set; }

        private EventBus _bus;

        [Inject]
        public void Construct(EventBus eventBus)
        {
            _bus = eventBus;
        }

        private CancellationTokenSource _tokenSource;

        private IEnumerator Start()
        {
            yield return new WaitForSeconds(1);
            var startTask = 0;
#if UNITY_EDITOR
            startTask = StartTask;
#endif
            _tokenSource = new CancellationTokenSource();
            ExecuteTasks(_tokenSource.Token, startTask);
        }

        private void OnDestroy() => _tokenSource.Cancel();

        private async UniTask ExecuteTasks(CancellationToken token, int startTaskIndex = 0)
        {
            _bus.Raise(new TaskSystemStarted(this));
            for (int i = startTaskIndex; i < Tasks.Count; i++)
            {
                // Doing this because often last task is something like "Congratulations! You've done the scenario"
                if (i == Tasks.Count - 1)
                    _bus.Raise(new TaskSystemEnd(this));
                
                var task = Tasks[i];
                task.BeforeStart();

                _bus.Raise(new TaskStartedEvent(task));

                var execution = task.Execute();
                while (execution.Status == UniTaskStatus.Pending && !token.IsCancellationRequested)
                    await UniTask.NextFrame();

                task.CompleteTask();

                _bus.Raise(new TaskCompleteEvent(task));

                if (token.IsCancellationRequested)
                    break;
            }
        }

#if UNITY_EDITOR
        public void SetupAudioData()
        {
            for (int i = 0; i < Tasks.Count; i++)
            {
                UnityEditor.EditorUtility.SetDirty(Tasks[i]);
                Tasks[i].Data.SetAudio();
                
                if(Tasks[i] is SequentialTask sequential)
                    sequential.SetupAudioData();

                if (i < 1) continue;
                var prevDescription = Tasks[i - 1].Data.Description;
                var currentDescription = Tasks[i].Data.Description;
                Tasks[i].Data.DisableAudio = prevDescription.TableEntryReference.KeyId == currentDescription.TableEntryReference.KeyId;
            }
        }
#endif
    }
    
    public struct TaskStartedEvent : IEvent
        {
            public TaskStartedEvent(ITask task)
            {
                Task = task;
            }
    
            public ITask Task { get; private set; }
            public TaskData Data => Task.Data;
        }
        
        public struct TaskCompleteEvent : IEvent
        {
            public TaskCompleteEvent(ITask task)
            {
                Task = task;
            }
    
            public ITask Task { get; private set; }
        }
        
        public struct TaskSystemStarted : IEvent
        {
            public TaskSystemStarted(TaskSystem taskSystem)
            {
                TaskSystem = taskSystem;
            }
            
            public TaskSystem TaskSystem { get; private set; }
        }
        
        public struct TaskSystemEnd : IEvent
        {
            public TaskSystemEnd(TaskSystem taskSystem)
            {
                TaskSystem = taskSystem;
            }
            
            public TaskSystem TaskSystem { get; private set; }
        }
}