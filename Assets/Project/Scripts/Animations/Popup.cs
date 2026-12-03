using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

public class Popup : MonoBehaviour
{
    [field: SerializeField] public float ScaleChangingDuration { get; set; } = 1.5f;
    public Vector3 HidenScale => new Vector3(_hidenScale, _hidenScale, _hidenScale);
    [SerializeField] private float _hidenScale;
    public Vector3 ShownScale => new Vector3(_shownScale, _shownScale, _shownScale);
    [SerializeField] private float _shownScale;

    protected bool IsShown => isShown;
    private bool isShown;

    public void Show()
    {
        transform.DOScale(new Vector3(_shownScale, _shownScale, _shownScale), ScaleChangingDuration);
        isShown = true;
    }

    public void Hide()
    {
        transform.DOScale(new Vector3(_hidenScale, _hidenScale, _hidenScale), ScaleChangingDuration);
        isShown = false;
    }

    public void Toggle()
    {
        if (isShown)
            Hide();
        else
            Show();
    }
}
