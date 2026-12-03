using BigDreamLab;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRSizeChanger : InteractableObserver
{
    [Range(1, 2)]
    [SerializeField] private float multiplierMax;
    [Range(0.5f, 1)]
    [SerializeField] private float multiplierMin;
    [SerializeField] private float scaleChangeSpeed = 50f;
    private bool isSelectedByTwo = false;
    private Vector3 initialScale;
    private float initialDistance;
    private float maxScale;
    private float minScale;

    private void Awake()
    {
        initialScale = transform.localScale;
        maxScale = initialScale.x * multiplierMax;
        minScale = initialScale.x * multiplierMin;
    }

    private void FixedUpdate()
    {
        if (isSelectedByTwo)
        {
            ApplyScaleChange();
        }
        else
        {
            transform.localScale = initialScale;
        }
    }

    protected override void OnSelectEntered(SelectEnterEventArgs arg0)
    {
        // **КЛЮЧЕВАЯ ПРОВЕРКА:** Проверяем, что количество интеракторов, выбравших объект, равно 2.
        if (interactable.interactorsSelecting.Count >= 2)
        {
            isSelectedByTwo = true;
            InitializeTwoHandedGrab();
        }
    }

    protected override void OnSelectExited(SelectExitEventArgs arg0)
    {
        // Проверяем, что количество интеракторов стало меньше 2.
        // Это гарантирует, что мы перестанем масштабировать, когда хотя бы один интерактор отпустит объект.
        if (interactable.interactorsSelecting.Count < 2)
        {
            initialScale = transform.localScale;
            isSelectedByTwo = false;
        }
    }

    /// <summary>
    /// Инициализирует начальные значения при захвате двумя руками.
    /// </summary>
    private void InitializeTwoHandedGrab()
    {
        // Получаем список интеракторов, которые выбрали объект
        var interactors = interactable.interactorsSelecting;
        // Должно быть 2 интерактора, если мы здесь
        if (isSelectedByTwo)
        {
            // Берем первые два интерактора
            var interactor1 = interactors[0];
            var interactor2 = interactors[1];

            // Вычисляем начальное расстояние между точками захвата
            initialDistance = Vector3.Distance(
        interactor1.transform.position,
        interactor2.transform.position
        );
            initialScale = transform.localScale;
        }
        else
        {
            // Это должно быть защитой от неожиданных состояний
            isSelectedByTwo = false;
        }
    }

    /// <summary>
    /// Применяет изменение масштаба на основе движения рук.
    /// </summary>
    private void ApplyScaleChange()
    {
        var interactors = interactable.interactorsSelecting;
        if (isSelectedByTwo)
        {
            var interactor1 = interactors[0];
            var interactor2 = interactors[1];
            // 1. Вычисляем текущее расстояние между интеракторами
            float currentDistance = Vector3.Distance(
            interactor1.transform.position,
            interactor2.transform.position
            );
            // 2. Вычисляем коэффициент изменения (насколько текущее расстояние отличается от начального)
            float scaleFactor = currentDistance / initialDistance;
            // 3. Устанавливаем новый масштаб, ограничивая его для стабильности (не обязательно, но полезно)
            float scale = Mathf.Clamp(initialScale.x * scaleFactor, minScale, maxScale);
            Vector3 newScale = new Vector3(scale, scale, scale);
            // Плавное изменение (опционально)
            transform.localScale = Vector3.Lerp(
            transform.localScale,
            newScale,
            Time.deltaTime * scaleChangeSpeed
            );
        }
    }
}