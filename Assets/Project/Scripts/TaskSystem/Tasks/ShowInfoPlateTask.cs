using BigDreamLab;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Localization;

namespace TaskSystem
{
    /// <summary>
    /// Показывает зелёную плашку с результатом (InfoPlate) и ждёт заданное время.
    /// </summary>
    public class ShowInfoPlateTask : MonoBehaviourTask
    {
        [SerializeField] private InfoPlate _plate;
        [Tooltip("Текст плашки. Пусто — остаётся текст, уже заданный в самой плашке")]
        [SerializeField] private LocalizedString _text;
        [SerializeField] private float _duration = 4f;
        [SerializeField] private bool _hideOnComplete = true;

        public override void BeforeStart()
        {
            base.BeforeStart();
            _plate.Show(_text);
        }

        public override async UniTask Execute()
        {
            await UniTask.WaitForSeconds(_duration);
        }

        public override void CompleteTask()
        {
            if (_hideOnComplete) _plate.Hide();
            base.CompleteTask();
        }
    }
}
