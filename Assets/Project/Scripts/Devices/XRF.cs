using System;
using Kraken.AudioSystem;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Zenject;

public class XRF : MonoBehaviour
{
    [SerializeField] private XRBaseInteractable grab;
    [SerializeField] private AudioClip successSound;
    [SerializeField] private AudioClip canceledSound;
    [Tooltip("Необязательно: если задано, сканирование работает только после включения прибора")]
    [SerializeField] private BigDreamLab.PoweredDevice power;
    public event Action OnSearchingStarted;
    public event Action OnSearchingFinished;
    public event Action OnScanningCanceled;
    public event Action OnScanningStarted;
    public event Action OnScanningInterrupted;
    public event Action<Researchable> OnScanningFinished;
    private Researchable lastResearchable;
    private bool isScanning = false;
    private float scanningDuration = 5;
    private float scanningTime = 0;
    [Inject] private KrakenAudioSystem audioSystem;

    private void Start()
    {
        grab.activated.AddListener(StartScanning);
        grab.deactivated.AddListener(StopScanning);

        OnSearchingStarted?.Invoke();
    }

    private void Update()
    {
        if (isScanning)
        {
            if (scanningTime > scanningDuration)
            {
                scanningTime = 0;
                isScanning = false;
                OnScanningFinished?.Invoke(lastResearchable);
                audioSystem.PlayOneShot(successSound, transform.position);
            }
            else
            {
                scanningTime += Time.deltaTime;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Researchable researchable))
        {
            if (!lastResearchable && researchable.ByXRF)
            {
                lastResearchable = researchable;
                OnSearchingFinished?.Invoke();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Researchable researchable))
        {
            if (researchable == lastResearchable)
            {
                lastResearchable = null;
                if (isScanning)
                {
                    scanningTime = 0;
                    isScanning = false;
                    OnScanningInterrupted?.Invoke();
                    audioSystem.PlayOneShot(canceledSound, transform.position);
                }
                else
                    OnSearchingStarted?.Invoke();
            }
        }
    }

    private void StartScanning(ActivateEventArgs args)
    {
        // Первое нажатие курка включает прибор — сканирование не запускаем
        if (power && !power.IsReady)
            return;

        if (lastResearchable)
        {
            isScanning = true;
            OnScanningStarted?.Invoke();
        }
        else
        {
            OnScanningCanceled?.Invoke();
            audioSystem.PlayOneShot(canceledSound, transform.position);
        }
    }

    private void StopScanning(DeactivateEventArgs args)
    {
        if (isScanning)
        {
            scanningTime = 0;
            isScanning = false;
            OnScanningInterrupted?.Invoke();
            audioSystem.PlayOneShot(canceledSound, transform.position);
        }

    }
}