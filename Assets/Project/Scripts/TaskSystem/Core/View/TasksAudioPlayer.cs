using BigDreamLab;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Zenject;

namespace TaskSystem
{
    public class TasksAudioPlayer : MonoBehaviour, IEventReceiver<TaskStartedEvent>
    {
        public UniqueId Id { get; } = new UniqueId();
        [SerializeField] private AudioSource audioSource;
        [Inject] private EventBus _eventBus;
        private void OnEnable() => _eventBus.Register<TaskStartedEvent>(this);
        private void OnDisable() => _eventBus.Unregister<TaskStartedEvent>(this);
        private CancellationTokenSource tokenSource;
        public void OnEvent(TaskStartedEvent @event)
        {
            if (tokenSource != null) tokenSource.Cancel();

            tokenSource = new CancellationTokenSource();
            PlayAudioDescription(@event.Data, tokenSource.Token);
        }

        private async UniTask PlayAudioDescription(TaskData data, CancellationToken token)
        {
            if (string.IsNullOrEmpty(data.AudioDescription.TableEntryReference.Key) && data.AudioDescription.TableEntryReference.KeyId == 0) return;
            if (data.DisableAudio) return;

            var handle = data.AudioDescription.LoadAssetAsync();
            await handle;
            if (handle.Status == AsyncOperationStatus.Succeeded && handle.Result)
            {
                audioSource.clip = handle.Result;
                audioSource.Play();
                await UniTask.WaitForSeconds(handle.Result.length, cancellationToken: token);
            }

            if (handle.IsValid())
                Addressables.Release(handle);
        }
    }
}