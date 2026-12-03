using Cysharp.Threading.Tasks;
using TaskSystem;
using UnityEngine;

public class LensTask : MonoBehaviourTask
{
    [SerializeField] private Lens lens;
    [SerializeField] private Researchable target;
    [SerializeField] private float researchDuration = 3;
    private float researchTime = 0;
    private bool isResearching = false;

    public override void BeforeStart()
    {
        base.BeforeStart();
        lens.OnResearchStarted += ResearchStarted;
        lens.OnResearchStopped += ResearchStopped;
    }

    private void ResearchStarted(Researchable res)
    {
        if (res == target)
            isResearching = true;
    }

    private void ResearchStopped(Researchable res)
    {
        if (res == target)
            isResearching = false;
    }

    public override async UniTask Execute()
    {
        while (researchTime < researchDuration)
        {
            if (isResearching)
                researchTime += Time.deltaTime;
            else
                researchTime = 0f;

            await UniTask.Yield();
        }
    }

    public override void CompleteTask()
    {
        base.CompleteTask();
        lens.OnResearchStarted -= ResearchStarted;
        lens.OnResearchStopped -= ResearchStopped;
    }

}
