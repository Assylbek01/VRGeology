using System;
using BigDreamLab;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using Zenject;

public class Sketch : InteractableObserver
{
    [SerializeField] private Sprite sprite;
    private SketchUI sketchUI;
    public event Action OnDrawn;
    private EventBus bus;
    [Inject]
    public void Construct(EventBus eventBus)
    {
        bus = eventBus;
    }

    protected override void OnFirstSelectEntered(SelectEnterEventArgs args)
    {
        bus.Raise(new SketchGrabbedEvent(this));
    }

    protected override void OnLastSelectExited(SelectExitEventArgs args)
    {
        bus.Raise(new SketchReleasedEvent(this));

        if (sketchUI)
        {
            //sketchUI.DrawSketch(sprite);
            OnDrawn?.Invoke();
            Destroy(gameObject);
        }
    }

    public void SetFitableUI(SketchUI ui)
    {
        sketchUI = ui;
    }
}

public struct SketchGrabbedEvent : IEvent
{
    public SketchGrabbedEvent(Sketch sketch)
    {
        Sketch = sketch;
    }
    public Sketch Sketch { get; private set; }
}

public struct SketchReleasedEvent : IEvent
{
    public SketchReleasedEvent(Sketch sketch)
    {
        Sketch = sketch;
    }
    public Sketch Sketch { get; private set; }
}
