using UnityEngine;
using DG.Tweening;
using System;
using Zenject;
using Kraken.AudioSystem;
using BigDreamLab; // Подключаем DOTween

public class Backpack : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private ActivatableOutline outline;
    [SerializeField] private AudioClip spawnedSound;
    [SerializeField] private AudioClip takenSound;
    [Inject] KrakenAudioSystem audioSystem;
    private bool isActivated = false;
    private int defaultLayerMask = 1 << 0;
    private IDevice lastDevice;
    public event Action OnDeviceTaken;
    public event Action OnDeviceDropped;

    public void SpawnBackpack()
    {
        Vector3 rayOrigin = target.position + target.forward * 1f + Vector3.up * 100;
        Ray ray = new Ray(rayOrigin, Vector3.down);

        if (Physics.Raycast(ray, out RaycastHit hit, 150f, defaultLayerMask, QueryTriggerInteraction.Ignore))
        {
            Vector3 startPos = hit.point + Vector3.up * 1f;

            transform.position = startPos;

            // Направление "вперед" рюкзака = к target
            Vector3 forward = (target.position - hit.point).normalized;
            forward.y = 0;
            // Убираем проекцию на нормаль, чтобы forward был в плоскости поверхности
            forward = Vector3.ProjectOnPlane(forward, hit.normal).normalized;

            // Собираем итоговую ориентацию
            Quaternion lookRot = Quaternion.LookRotation(-forward, hit.normal);
            transform.rotation = lookRot;

            gameObject.SetActive(true);
            rb.isKinematic = true;
            transform.DOMove(hit.point, 0.6f)
                .SetEase(Ease.InCubic).OnComplete(() => { audioSystem.PlayOneShot(spawnedSound, transform.position); isActivated = true; });
        }
        else
        {
            Debug.LogWarning("Луч не нашел поверхность под игроком!");
        }
    }

    public void HideBackpack()
    {
        isActivated = false;
        rb.isKinematic = true;
        Vector3 targetPoint = transform.position + Vector3.up * 1;
        transform.DOMove(targetPoint, 0.6f)
            .SetEase(Ease.InCubic).OnComplete(() => gameObject.SetActive(false));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActivated)
            return;
        if (other.transform.TryGetComponent(out IDevice device) && !device.IsTaken)
        {
            lastDevice = device;
            outline.Activate();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!isActivated)
            return;
        if (lastDevice != null && !lastDevice.Interactable.isSelected)
        {
            lastDevice.PutInBackpack(this, DeviceTaken);
            outline.Deactivate();
            lastDevice = null;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!isActivated)
            return;

        if (other.transform.TryGetComponent(out IDevice device))
        {
            if (lastDevice == device)
            {
                lastDevice = null;
                outline.Deactivate();
            }
        }
    }

    private void DeviceTaken()
    {
        audioSystem.PlayOneShot(takenSound, transform.position);
        OnDeviceTaken?.Invoke();
    }

}
