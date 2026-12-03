using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace TaskSystem
{
    public class AudioPlayerTask : MonoBehaviourTask
    {
        [SerializeField] private float _aftetAudioDelay = 0;
        public override async UniTask Execute()
        {
            if (!string.IsNullOrEmpty(Data.AudioDescription.TableEntryReference.Key))
            {
                var handle = Data.AudioDescription.LoadAssetAsync();
                await handle;

                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    await UniTask.WaitForSeconds(handle.Result.length);
                }

                if (handle.IsValid())
                    Addressables.Release(handle);

                await UniTask.WaitForSeconds(_aftetAudioDelay);
            }
            else
            {
                Debug.LogError("There is no audioDescription");
            }
        }
    }
}