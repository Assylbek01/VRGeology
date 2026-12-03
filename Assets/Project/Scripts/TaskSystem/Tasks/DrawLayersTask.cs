using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TaskSystem;
using UnityEngine;

public class DrawLayersTask : MonoBehaviourTask
{
    [SerializeField] private List<SketchUI> sketches;

    public override void BeforeStart()
    {
        base.BeforeStart();

        foreach (SketchUI sketch in sketches)
        {
            sketch.OnDrawn += Drawn;
        }
    }

    public override async UniTask Execute()
    {
        await UniTask.WaitUntil(() => sketches.Count == 0);
    }

    private void Drawn(SketchUI sketch)
    {
        sketch.OnDrawn -= Drawn;
        sketches.Remove(sketch);
    }

    public override void CompleteTask()
    {
        base.CompleteTask();
        foreach (SketchUI sketch in sketches)
        {
            sketch.OnDrawn -= Drawn;
        }
    }
}
