using UnityEngine;
using BigDreamLab;
using UnityEngine.UI;
using Zenject;
public class SketchTextButton : MonoBehaviour, IEventReceiver<SketchTextSelectedEvent>
{
    public UniqueId Id { get; } = new UniqueId();
    [field: SerializeField] public string Text { get; private set; }
    [SerializeField] private Button button;
    [SerializeField] private Image outline;

    private EventBus bus;

    [Inject]
    public void Construct(EventBus eventBus)
    {
        bus = eventBus;
    }

    private void Start()
    {
        button.onClick.AddListener(SelectButton);
        bus.Register(this);
    }

    private void SelectButton()
    {
        bus.Raise(new SketchTextSelectedEvent(this));
    }


    public void OnEvent(SketchTextSelectedEvent @event)
    {
        outline.color = @event.SketchTextButton == this ? Color.cyan : Color.white;
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(SelectButton);
        bus.Unregister(this);
    }
}
public struct SketchTextSelectedEvent : IEvent
{
    public SketchTextSelectedEvent(SketchTextButton sketchTypeButton)
    {
        SketchTextButton = sketchTypeButton;
    }
    public SketchTextButton SketchTextButton { get; private set; }
}
