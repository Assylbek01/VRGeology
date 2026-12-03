using System;
using Cysharp.Threading.Tasks;
using TaskSystem;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace BigDreamLab
{
    public class TaskSystemTimer : MonoBehaviour, IEventReceiver<TaskSystemStarted>, IEventReceiver<TaskSystemEnd>
    {
        public UniqueId Id { get; } = new UniqueId();
        private EventBus _eventBus;
        public static float ElapsedTime { get; private set; } = 0;
        [SerializeField] private TextMeshProUGUI _display;
        [SerializeField] private bool _cleanOnStart = true;

        [Inject]
        private void Construct(EventBus eventBus)
        {
            _eventBus = eventBus;
            _eventBus.Register(this as IEventReceiver<TaskSystemStarted>);
            _eventBus.Register(this as IEventReceiver<TaskSystemEnd>);

            if (_cleanOnStart)
                ElapsedTime = 0f;
        }

        public void OnEvent(TaskSystemStarted taskSystemStarted)
        {
            Timer();
        }

        public void OnEvent(TaskSystemEnd taskSystemEnd)
        {
            _didTaskSystemEnd = true;
        }

        private bool _didTaskSystemEnd = false;
        public async void Timer()
        {
            while (!_didTaskSystemEnd)
            {
                ElapsedTime += Time.deltaTime;
                _display.text = $"{ElapsedTime:0.00}s";
                await UniTask.NextFrame();
            }
        }
    }
}