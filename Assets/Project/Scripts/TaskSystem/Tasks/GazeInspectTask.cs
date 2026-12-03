using BigDreamLab;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TaskSystem
{
    /// <summary>
    /// Ждёт, пока игрок досмотрит объект взглядом: иконка «глаз» (GazeInteractionProgress)
    /// заполняется до конца. Используется для осмотра каски, карты, экранов XRF и GPS.
    /// </summary>
    public class GazeInspectTask : MonoBehaviourTask
    {
        [SerializeField] private GazeInteractionProgress _progress;
        [Tooltip("Необязательно: объект с иконкой «глаз», который включается на время задачи")]
        [SerializeField] private GameObject _gazeIndicator;

        private bool _isDone;

        public override void BeforeStart()
        {
            base.BeforeStart();

            _isDone = false;
            if (_gazeIndicator) _gazeIndicator.SetActive(true);
            _progress.ProgressChanged += OnProgressChanged;
        }

        public override async UniTask Execute()
        {
            await UniTask.WaitUntil(() => _isDone);
        }

        public override void CompleteTask()
        {
            _progress.ProgressChanged -= OnProgressChanged;
            base.CompleteTask();
        }

        private void OnDestroy()
        {
            if (_progress) _progress.ProgressChanged -= OnProgressChanged;
        }

        private void OnProgressChanged(float progress)
        {
            if (progress >= 1f) _isDone = true;
        }
    }
}
