using Cysharp.Threading.Tasks;
using TaskSystem;
using UnityEngine;

public class XRFTask : MonoBehaviourTask
{
    [SerializeField] private XRF device;
    [SerializeField] private Researchable target;
    private bool isRaised = false;
    public override void BeforeStart()
    {
        base.BeforeStart();

        device.OnScanningFinished += CheckResearchable;
    }

    public override async UniTask Execute()
    {
        await UniTask.WaitUntil(() => isRaised);
    }

    public override void CompleteTask()
    {
        base.CompleteTask();
        
        device.OnScanningFinished -= CheckResearchable;
    }


    private void CheckResearchable(Researchable researchable)
    {
        isRaised = target == researchable;
    }
}
