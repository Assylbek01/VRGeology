using Cysharp.Threading.Tasks;
using TaskSystem;
using UnityEngine;

public class WalkieTalkieTask : MonoBehaviourTask
{
    [SerializeField] private WalkieTalkie walkieTalkie;
    [SerializeField] private float duration;
    private bool isActive = false;

    public override void BeforeStart()
    {
        base.BeforeStart();

        walkieTalkie.OnWalkieTalkieActivated += Activated;
        walkieTalkie.OnWalkieTalkieDeactivated += Deactivated;
    }

    private void Activated()
    {
        isActive = true;
    }

    private void Deactivated()
    {
        isActive = false;
    }

    public async override UniTask Execute()
    {
        float time = 0f;

        while (time < duration)
        {
            if (isActive)
                time += Time.deltaTime;
            else
                time = 0f;

            await UniTask.Yield();
        }
    }

    public override void CompleteTask()
    {
        base.CompleteTask();

        walkieTalkie.OnWalkieTalkieActivated -= Activated;
        walkieTalkie.OnWalkieTalkieActivated -= Deactivated;
    }

}
