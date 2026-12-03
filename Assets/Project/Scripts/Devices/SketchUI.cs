using System;
using BigDreamLab;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

public enum SketchType
{
    Сlay,
    Sand,
    Pebble,
    Sandstone,
    Granite,
    Quartzite
}

public class SketchUI : MonoBehaviour, IPointerDownHandler, IEventReceiver<SketchTypeSelectedEvent>
{
    public UniqueId Id { get; } = new UniqueId();
    [SerializeField] private SketchType validType;
    [SerializeField] private Image image;
    [SerializeField] private Image outline;
    private Tween outlineTween;
    private float flashDuration = 0.5f;
    private SketchTypeButton selectedButton = null;
    public event Action<SketchUI> OnDrawn;
    private EventBus bus;
    [Inject]
    public void Construct(EventBus eventBus)
    {
        bus = eventBus;
    }

    private void Start()
    {
        bus.Register(this);
    }

    public void OnEvent(SketchTypeSelectedEvent @event)
    {
        selectedButton = @event.SketchTypeButton;
    }


    public void OnPointerDown(PointerEventData eventData)
    {
        if (selectedButton && selectedButton.Type == validType)
        {
            image.sprite = selectedButton.Sprite;
            image.color = Color.white;
            FlashOutline(Color.green, flashDuration);
            OnDrawn?.Invoke(this);
            Destroy(this);
        }
        else
        {
            FlashOutline(Color.red, flashDuration);
        }
    }

    private void FlashOutline(Color targetColor, float duration)
    {
        outlineTween?.Kill();

        outline.color = targetColor;

        outlineTween = DOTween
            .To(() => outline.color, c => outline.color = c, Color.black, duration)
            .SetEase(Ease.InOutSine);
    }

    public void SetType(SketchType newType)
    {
        validType = newType;
    }

    private void OnDestroy()
    {
        bus.Unregister(this);
    }
}
