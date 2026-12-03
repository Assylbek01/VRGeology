using Cysharp.Threading.Tasks;
using TaskSystem;
using UnityEngine;

public class SprayTask : MonoBehaviourTask
{
    [SerializeField] private SprayTarget[] sprayTargets;
    [SerializeField] private int needToSpray;
    private int counter = 0;

    public override void BeforeStart()
    {
        base.BeforeStart();
        foreach (SprayTarget target in sprayTargets)
        {
            target.OnSprayed += HandleSprayed;
        }
    }
    public override async UniTask Execute()
    {
        await UniTask.WaitUntil(() => counter >= needToSpray);
    }

    public override void CompleteTask()
    {
        foreach (SprayTarget target in sprayTargets)
        {
            target.OnSprayed -= HandleSprayed;
        }
        base.CompleteTask();
    }

    private void HandleSprayed()
    {
        counter++;
    }
}
