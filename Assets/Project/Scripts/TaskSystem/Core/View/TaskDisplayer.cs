using TaskSystem;
using TMPro;
using UnityEngine;
using Zenject;

namespace BigDreamLab
{
    public class TaskDisplayer : MonoBehaviour, IEventReceiver<TaskStartedEvent>
    {
        public UniqueId Id { get; } = new UniqueId();
        [Inject] private EventBus _eventBus;

        [SerializeField] private TextMeshProUGUI _headerDisplay;
        [SerializeField] private TextMeshProUGUI _descriptionDisplay;

        private void OnEnable() => _eventBus.Register<TaskStartedEvent>(this);
        private void OnDisable() => _eventBus.Unregister<TaskStartedEvent>(this);

        public void OnEvent(TaskStartedEvent args)
        {
            var data = args.Data;
            if (data.Header.TableEntryReference.KeyId != 0)
                _headerDisplay.text = data.Header.GetLocalizedString();

            if (data.Description.TableEntryReference.KeyId != 0)
                _descriptionDisplay.text = data.Description.GetLocalizedString(); ;
        }
    }
}