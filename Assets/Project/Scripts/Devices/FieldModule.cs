using BigDreamLab;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class FieldModule : MonoBehaviour, IEventReceiver<SeismicScanningStartedEvent>, IEventReceiver<SeismicScanningStoppedEvent>
{
    public UniqueId Id { get; } = new UniqueId();
    [SerializeField] private ParticleSystem waveCollectorPS;

    private EventBus bus;
    [Inject]
    public void Construct(EventBus eventBus)
    {
        bus = eventBus;
    }

    private void Start()
    {
        bus.Register<SeismicScanningStartedEvent>(this);
        bus.Register<SeismicScanningStoppedEvent>(this);
    }

    public async void OnEvent(SeismicScanningStartedEvent data)
    {
        float distance = (data.StartPoint - transform.position).magnitude - (waveCollectorPS.main.startSize.constant * 0.5f);
        float delay = distance / data.WaveSpeed;
        await UniTask.WaitForSeconds(delay);
        Debug.Log("salam2");
        waveCollectorPS.Play();
    }

    public async void OnEvent(SeismicScanningStoppedEvent data)
    {
        float distance = (data.StartPoint - transform.position).magnitude;
        float delay = distance / data.WaveSpeed;
        await UniTask.WaitForSeconds(delay);
        Debug.Log("salam2");
        waveCollectorPS.Stop();
    }

    public void Oestroy()
    {
        bus.Unregister<SeismicScanningStartedEvent>(this);
        bus.Unregister<SeismicScanningStoppedEvent>(this);
    }
}
