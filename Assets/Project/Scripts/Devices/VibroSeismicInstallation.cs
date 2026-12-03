using BigDreamLab;
using UnityEngine;
using Zenject;

public class VibroSeismicInstallation : MonoBehaviour
{
    [SerializeField] private ParticleSystem scanPS;
    [SerializeField] private ParticleSystem shakingPS;
    [SerializeField] private AudioSource scaningAudio;
    [SerializeField] private Transform oscillatorTr;
    private bool isScanning = false;
    private Vector3 initialPosition;
    private float maxShift = 0.004f;
    [SerializeField] private float waveSpeed = 8;
    private EventBus bus;

    [Inject]
    public void Construct(EventBus eventBus)
    {
        bus = eventBus;
    }

    private void Start()
    {
        float distance = scanPS.main.startSize.constant * 0.5f;
        float time = scanPS.main.startLifetime.constant;
        waveSpeed = distance / time;
    }

    private void Update()
    {
        if (isScanning)
        {
            Vector3 shift = Random.insideUnitSphere;
            oscillatorTr.position = initialPosition + shift * maxShift;
        }
    }

    [ContextMenu("StartScanning")]
    public void StartScanning()
    {
        bus.Raise(new SeismicScanningStartedEvent(transform.position, waveSpeed));

        scanPS.Play();
        shakingPS.Play();
        scaningAudio.Play();
        initialPosition = oscillatorTr.position;

        isScanning = true;
    }

    public void StopScanning()
    {
        bus.Raise(new SeismicScanningStoppedEvent(transform.position, waveSpeed));

        scanPS.Stop();
        shakingPS.Stop();
        scaningAudio.Stop();

        isScanning = false;
    }
}

public struct SeismicScanningStartedEvent : IEvent
{
    public SeismicScanningStartedEvent(Vector3 point, float speed)
    {
        StartPoint = point;
        WaveSpeed = speed;
    }
    public Vector3 StartPoint { get; private set; }
    public float WaveSpeed { get; private set; }
}

public struct SeismicScanningStoppedEvent : IEvent
{
    public SeismicScanningStoppedEvent(Vector3 point, float speed)
    {
        StartPoint = point;
        WaveSpeed = speed;
    }
    public Vector3 StartPoint { get; private set; }
    public float WaveSpeed { get; private set; }
}