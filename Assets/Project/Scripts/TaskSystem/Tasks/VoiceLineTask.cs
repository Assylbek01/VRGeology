using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace TaskSystem
{
    /// <summary>
    /// Реплика без действия игрока (приветствие, «Без навигации выход запрещён», финал).
    /// Ждёт длительность озвучки. Пока озвучки нет — ждёт время чтения текста,
    /// чтобы сценарий можно было проходить до записи аудио.
    /// </summary>
    public class VoiceLineTask : MonoBehaviourTask
    {
        [SerializeField] private float _afterDelay = 0.3f;
        [Tooltip("Скорость чтения, если озвучки ещё нет (символов в секунду)")]
        [SerializeField] private float _charsPerSecond = 14f;
        [SerializeField] private float _minDuration = 2f;

        public override async UniTask Execute()
        {
            var token = this.GetCancellationTokenOnDestroy();
            var duration = await GetAudioDuration();

            if (duration <= 0f)
                duration = await GetReadingDuration();

            await UniTask.WaitForSeconds(duration + _afterDelay, cancellationToken: token);
        }

        private async UniTask<float> GetAudioDuration()
        {
            var audio = Data.AudioDescription;
            if (Data.DisableAudio || audio == null || audio.IsEmpty)
                return 0f;

            try
            {
                var handle = audio.LoadAssetAsync();
                var clip = await handle.Task;
                var length = handle.Status == AsyncOperationStatus.Succeeded && clip ? clip.length : 0f;

                if (handle.IsValid())
                    Addressables.Release(handle);

                return length;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[{name}] озвучка не загрузилась: {e.Message}");
                return 0f;
            }
        }

        private async UniTask<float> GetReadingDuration()
        {
            if (Data.Description == null || Data.Description.IsEmpty)
                return _minDuration;

            var text = await Data.Description.GetLocalizedStringAsync().Task;
            return Mathf.Max(_minDuration, (text?.Length ?? 0) / Mathf.Max(1f, _charsPerSecond));
        }
    }
}
