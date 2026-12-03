using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;


public abstract class SketchUIBase : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image outline;
    [SerializeField] private bool destroySketchButton = false;
    protected SketchTextButton selectedButton = null;
    private Tween outlineTween;
    public event Action<SketchUIBase> OnFilled;

    private void Awake()
    {
        button.onClick.AddListener(OnClick);
    }

    protected abstract void OnClick();

    protected void FlashOutline(Color targetColor, float duration)
    {
        outlineTween?.Kill();

        outline.color = targetColor;

        outlineTween = DOTween
            .To(() => outline.color, c => outline.color = c, Color.gray, duration)
            .SetEase(Ease.InOutSine);
    }

    protected void Selected()
    {
        outline.color = Color.cyan;
    }

    protected void Deselected()
    {
        outline.color = Color.white;
    }

    protected void Filled()
    {
        OnFilled?.Invoke(this);

        if (destroySketchButton)
            Destroy(selectedButton.gameObject);
    }
}
