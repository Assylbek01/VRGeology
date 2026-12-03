using System;
using BigDreamLab;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SketchTextUI : SketchUIBase, IEventReceiver<SketchTextSelectedEvent>
{
    public UniqueId Id { get; } = new UniqueId();
    [SerializeField] private TextMeshProUGUI textField;
    [SerializeField] private SketchTextButton validButton;
    private Tween textTween;
    private float flashDuration = 0.5f;
    private Color baseColor = Color.gray;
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

    public void OnEvent(SketchTextSelectedEvent @event)
    {
        selectedButton = @event.SketchTextButton;
    }

    protected override void OnClick()
    {
        if (selectedButton && selectedButton == validButton)
        {
            textField.text = selectedButton.Text;
            baseColor = Color.white;
            FlashOutline(Color.green, flashDuration);
            FlashText(Color.green, flashDuration);
            Filled();
            Destroy(this);
        }
        else
        {
            FlashOutline(Color.red, flashDuration);
        }
    }

    private void FlashText(Color targetColor, float duration)
    {
        textTween?.Kill();

        textField.color = targetColor;

        textTween = DOTween
            .To(() => textField.color, c => textField.color = c, baseColor, duration)
            .SetEase(Ease.InOutSine);
    }

    private void OnDestroy()
    {
        bus.Unregister(this);
    }
}
