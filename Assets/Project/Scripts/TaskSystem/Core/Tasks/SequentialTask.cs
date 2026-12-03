using BigDreamLab;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace TaskSystem
{
    public class SequentialTask : MonoBehaviourTask
    {
        [SerializeField] private bool _raiseEvents;
        [field: FormerlySerializedAs("_subTasks")]
        [field: SerializeField] public List<MonoBehaviourTask> SubTasks { get; private set; }
        [SerializeField] private int _startIndex;
        private EventBus _bus;

        [Inject]
        public void Constrcut(EventBus bus)
        {
            _bus = bus;
        }
        private CancellationTokenSource _tokenSource;

        private void OnDestroy()
        {
            _tokenSource?.Cancel();
        }

        public override async UniTask Execute()
        {
            _tokenSource = new CancellationTokenSource();
            int index = 0;

#if UNITY_EDITOR
            index = _startIndex;
#endif

            for (; index < SubTasks.Count; index++)
            {
                var task = SubTasks[index];
                task.BeforeStart();

                if (_raiseEvents)
                    _bus.Raise(new TaskStartedEvent(task));

                var execution = task.Execute();
                while (execution.Status == UniTaskStatus.Pending && !_tokenSource.IsCancellationRequested)
                    await UniTask.NextFrame();

                task.CompleteTask();

                if (_raiseEvents)
                    _bus.Raise(new TaskCompleteEvent(task));

                if (_tokenSource.IsCancellationRequested)
                    break;
            }
        }

#if UNITY_EDITOR
        [ContextMenu("Setup Audio Data")]
        public void SetupAudioData()
        {
            for (int i = 0; i < SubTasks.Count; i++)
            {
                UnityEditor.EditorUtility.SetDirty(SubTasks[i]);
                
                if(SubTasks[i].Data == null) continue;
                SubTasks[i].Data.SetAudio();

                if (i < 1) continue;
                var prevDescription = SubTasks[i - 1].Data.Description;
                var currentDescription = SubTasks[i].Data.Description;
                var keyIDs = prevDescription.TableEntryReference.KeyId == currentDescription.TableEntryReference.KeyId;
                var str = SubTasks[i] + " " + SubTasks[i - 1] + "<br>";
                str += prevDescription.TableEntryReference.KeyId + " " +
                       currentDescription.TableEntryReference.KeyId + " " + keyIDs;
                
                if(keyIDs) Debug.Log(SubTasks[i]);
                SubTasks[i].Data.DisableAudio = keyIDs;
            }
        }
#endif
    }
}