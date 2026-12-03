using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Bag : MonoBehaviour, IDevice
{
    [field: SerializeField] public XRBaseInteractable Interactable { get; private set; }
    public bool IsTaken { get; private set; }
    public static int Counter = 0;
    [SerializeField] private Transform[] models;
    [SerializeField] private TextMeshProUGUI markingField;
    private List<Takeable> takeables = new List<Takeable>();
    private bool isFull = false;

    public event Action OnFilled;
    public event Action OnTakeableTaken;
    public event Action OnCleared;
    public event Action<Takeable> OnItemTaken;

    public bool Contains(Takeable takeable) => takeables.Contains(takeable);


    void OnTriggerEnter(Collider other)
    {
        if (isFull)
            return;

        // Коллайдер может висеть на дочернем объекте модели — ищем Takeable вверх по иерархии
        var takeable = other.GetComponentInParent<Takeable>();
        if (takeable && !takeables.Contains(takeable))
            Take(takeable);
    }

    private void Take(Takeable takeable)
    {
        takeable.Taken();
        takeable.transform.SetParent(transform);
        takeables.Add(takeable);

        int index = takeables.Count - 1;
        PlaceTakeable(takeable.transform, models[index]);
        OnItemTaken?.Invoke(takeable);

        if (models.Length == takeables.Count)
        {
            isFull = true;
            OnFilled?.Invoke();
        }
        else
        {
            OnTakeableTaken?.Invoke();
        }
    }

    private void PlaceTakeable(Transform takeable, Transform target)
    {
        float moveSpeed = 0.8f;
        float rotSpeed = 180f;

        float moveDuration = Vector3.Distance(takeable.localPosition, target.localPosition) / moveSpeed;
        float rotDuration = Quaternion.Angle(takeable.localRotation, target.localRotation) / rotSpeed;
        float scaleDuration = Vector3.Distance(takeable.localScale, target.localScale) / moveSpeed;

        // Запускаем параллельно в локальных координатах
        takeable.DOLocalMove(target.localPosition, moveDuration);
        takeable.DOLocalRotateQuaternion(target.localRotation, rotDuration);
        takeable.DOScale(target.localScale, scaleDuration);
    }

    public void Clear()
    {
        foreach (Takeable takeable in takeables)
            Destroy(takeable.gameObject);
        takeables.Clear();

        isFull = false;

        string text = "";

        text += "№\n";
        text += "Location:\n";
        text += "Date:";

        markingField.text = text;
        OnCleared?.Invoke();
    }

    public void Mark()
    {
        Counter++;
        var coordinates = GPSDevice.Instance.GetCoordinates();

        string text = "";

        text += $"№ {Counter}\n";
        text += $"Location: {coordinates.latitude:F4}, {coordinates.longitude:F4}\n";
        text += $"Date: {DateTime.Now:dd.MM.yyyy}";

        markingField.text = text;
    }

    public void PutInBackpack(Backpack backpack, Action takenEvent)
    {
        IsTaken = true;
        transform.position = backpack.transform.position + Vector3.up * 0.5f;
        transform.DOMove(backpack.transform.position, 1f)
                .SetEase(Ease.OutCubic)
                .OnComplete(() =>
                {
                    takenEvent?.Invoke();
                    gameObject.SetActive(false);
                });
    }

    public void DropFromBackPack(Backpack backpack)
    {
        IsTaken = false;
        transform.position = backpack.transform.position;
        gameObject.SetActive(true);
    }
}
