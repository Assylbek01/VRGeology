using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TaskSystem;
using UnityEngine;

public class FillSketchesTask : MonoBehaviourTask
{
    [SerializeField] private List<SketchUIBase> sketches;

    public override void BeforeStart()
    {
        base.BeforeStart();

        foreach (SketchUIBase sketch in sketches)
        {
            sketch.OnFilled += Filled;
        }
    }

    public override async UniTask Execute()
    {
        await UniTask.WaitUntil(() => sketches.Count == 0);
    }

    private void Filled(SketchUIBase sketch)
    {
        sketch.OnFilled -= Filled;
        sketches.Remove(sketch);
    }

    public override void CompleteTask()
    {
        base.CompleteTask();
        foreach (SketchUIBase sketch in sketches)
        {
            sketch.OnFilled -= Filled;
        }
    }
}
