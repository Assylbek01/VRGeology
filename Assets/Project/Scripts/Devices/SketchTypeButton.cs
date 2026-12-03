using BigDreamLab;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SketchTypeButton : MonoBehaviour, IEventReceiver<SketchTypeSelectedEvent>
{
    public UniqueId Id { get; } = new UniqueId();
    [field: SerializeField] public SketchType Type { get; private set; }
    [field: SerializeField] public Sprite Sprite { get; private set; }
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
        button.onClick.AddListener(SelectType);
        bus.Register(this);
    }

    private void SelectType()
    {
        bus.Raise(new SketchTypeSelectedEvent(this));
    }


    public void OnEvent(SketchTypeSelectedEvent @event)
    {
        outline.color = @event.SketchTypeButton == this ? Color.cyan : new Color(0, 0, 0, 0);
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(SelectType);
        bus.Unregister(this);
    }
}

public struct SketchTypeSelectedEvent : IEvent
{
    public SketchTypeSelectedEvent(SketchTypeButton sketchTypeButton)
    {
        SketchTypeButton = sketchTypeButton;
    }
    public SketchTypeButton SketchTypeButton { get; private set; }
}
