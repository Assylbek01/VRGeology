using Cysharp.Threading.Tasks;
using TaskSystem;
using UnityEngine;

public class ScrubTask : MonoBehaviourTask
{
    [SerializeField] private Scrubbable scrubbable;
    [SerializeField] private float scrubbedPercent = 0.1f;
    private bool isScrubbed = false;
    public override void BeforeStart()
    {
        base.BeforeStart();

        scrubbable.OnScrubbed += CheckPercent;
    }

    public override async UniTask Execute()
    {
        await UniTask.WaitUntil(() => isScrubbed);
    }

    public override void CompleteTask()
    {
        base.CompleteTask();

        scrubbable.OnScrubbed -= CheckPercent;
    }

    private void CheckPercent(float percent)
    {
        isScrubbed = percent > scrubbedPercent;
    }

}
