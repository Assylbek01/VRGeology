
using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

public class XRFUI : MonoBehaviour
{
    [SerializeField] private XRF device;
    [Header("Tips")]
    [SerializeField] private RectTransform statePage;
    [SerializeField] private Image stateIcon;
    [SerializeField] private TextMeshProUGUI stateField;
    [SerializeField] private XRFStateTip loadingStarted;
    [SerializeField] private XRFStateTip searchingStarted;
    [SerializeField] private XRFStateTip searchingFinished;
    [SerializeField] private XRFStateTip scanningCanceled;
    [SerializeField] private XRFStateTip scanningStarted;
    [SerializeField] private XRFStateTip scanningInterrupted;
    [SerializeField] private XRFStateTip scanningFinished;


    [Header("Results")]
    [SerializeField] private RectTransform resultPage;
    [SerializeField] private RectTransform resultContainer;
    [SerializeField] private ElementAdmixtureUI elmentAdmixturePrefab;
    private List<ElementAdmixtureUI> lastElements = new List<ElementAdmixtureUI>();

    private XRFStateTip lastTip;
    private Tween tempTipTween;
    private Tween animationTween;
    private Vector3 stateIconPos;
    private bool showResult;

    private void Awake()
    {
        device.OnSearchingStarted += SearchingStarted;
        device.OnSearchingFinished += SearchingFinished;
        device.OnScanningCanceled += ScanningCanceled;
        device.OnScanningStarted += ScanningStarted;
        device.OnScanningInterrupted += ScanningInterrupted;
        device.OnScanningFinished += ScanningFinished;

        stateIconPos = stateIcon.transform.localPosition;
    }

    private void SearchingStarted()
    {
        SetStateTip(searchingStarted);
    }

    private void SearchingFinished()
    {
        SetStateTip(searchingFinished);
    }

    private void ScanningStarted()
    {
        SetStateTip(scanningStarted, false);
    }

    private void ScanningCanceled()
    {
        resultPage.gameObject.SetActive(false);
        SetStateTipTemp(scanningCanceled);
    }

    private void ScanningInterrupted()
    {
        resultPage.gameObject.SetActive(false);
        SetStateTipTemp(scanningInterrupted);
    }

    private void ScanningFinished(Researchable researchable)
    {
        SetStateTipTemp(scanningFinished, 1);
        FillResultPage(researchable);
    }

    private void SetStateTip(XRFStateTip tip, bool setLast = true)
    {
        if (tempTipTween == null || !tempTipTween.IsActive())
        {
            stateIcon.sprite = tip.Sprite;
            stateField.text = tip.Localization.GetLocalizedString();
            AnimateStateTipIcon(tip.animation);
        }
        if (setLast)
            lastTip = tip;
    }

    private void SetStateTipTemp(XRFStateTip tip, float time = 1.5f)
    {
        stateIcon.sprite = tip.Sprite;
        stateField.text = tip.Localization.GetLocalizedString();
        AnimateStateTipIcon(tip.animation);

        tempTipTween?.Kill();

        tempTipTween = DOVirtual.DelayedCall(time, () =>
        {
            if (this && lastTip != null)
            {
                tempTipTween?.Kill();

                if (showResult)
                {
                    resultPage.gameObject.SetActive(true);
                    showResult = false;
                }
                else
                    SetStateTip(lastTip);
            }
        });

    }

    private void AnimateStateTipIcon(TipIconAnimation tipIconAnimation)
    {
        // Очищаем предыдущую анимацию
        animationTween?.Kill();
        stateIcon.transform.localPosition = stateIconPos;
        stateIcon.transform.localScale = Vector3.one;
        stateIcon.transform.localRotation = Quaternion.identity;

        switch (tipIconAnimation)
        {
            case TipIconAnimation.None:
                break;

            case TipIconAnimation.ZoomInOut:
                animationTween = stateIcon.transform
                    .DOScale(1.2f, 0.5f)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetEase(Ease.InOutSine);
                break;

            case TipIconAnimation.ZoomOutIn:
                stateIcon.transform.localScale = Vector3.one * 1.2f;
                animationTween = stateIcon.transform
                    .DOScale(1f, 0.5f)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetEase(Ease.InOutSine);
                break;

            case TipIconAnimation.Circle:
                float radius = 5f; // радиус движения
                float duration = 1f; // время одного круга

                Vector3 center = stateIcon.transform.localPosition; // центр окружности
                float startAngle = -90f; // снизу (в градусах)

                animationTween = DOTween.To(
                    () => 0f,
                    angle =>
                    {
                        float rad = Mathf.Deg2Rad * (startAngle + angle);
                        float x = Mathf.Cos(rad) * radius;
                        float y = Mathf.Sin(rad) * radius;
                        stateIcon.transform.localPosition = center + new Vector3(x, y, 0f);
                    },
                    360f,
                    duration
                )
                .SetLoops(-1, LoopType.Restart)
                .SetEase(Ease.Linear);
                break;

            case TipIconAnimation.Circular:
                animationTween = stateIcon.transform
                    .DOLocalRotate(new Vector3(0, 0, -360), 2f, RotateMode.FastBeyond360)
                    .SetLoops(-1, LoopType.Restart)
                    .SetEase(Ease.Linear);
                break;
        }
    }

    private void FillResultPage(Researchable researchable)
    {
        foreach (ElementAdmixtureUI elmentAdmixture in lastElements)
        {
            Destroy(elmentAdmixture.gameObject);
        }
        lastElements.Clear();

        foreach (ElementAdmixture elementAdmixture in researchable.AdmixturesPreset.Admixtures)
        {
            ElementAdmixtureUI element = Instantiate(elmentAdmixturePrefab, resultContainer);
            element.Initialize(elementAdmixture);
            lastElements.Add(element);
        }
        showResult = true;
    }

    private void OnDestroy()
    {
        device.OnSearchingStarted -= SearchingStarted;
        device.OnSearchingFinished -= SearchingFinished;
        device.OnScanningCanceled -= ScanningCanceled;
        device.OnScanningStarted -= ScanningStarted;
        device.OnScanningInterrupted -= ScanningInterrupted;
        device.OnScanningFinished -= ScanningFinished;
    }

    [Serializable]
    private class XRFStateTip
    {
        [field: SerializeField] public Sprite Sprite { get; private set; }
        [field: SerializeField] public LocalizedString Localization { get; private set; }
        [field: SerializeField] public TipIconAnimation animation { get; private set; }

    }
    private enum TipIconAnimation
    {
        None,
        ZoomInOut,
        ZoomOutIn,
        Circle,
        Circular
    }
}
