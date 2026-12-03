using Cysharp.Threading.Tasks;
using TaskSystem;
using UnityEngine;

public class MarkerDrawTask : MonoBehaviourTask
{
    [SerializeField] private WhiteboardMarker  _whiteboardMarker;

    private bool _startDraw;

    public override void BeforeStart()
    {
        _whiteboardMarker.TouchedWhiteboard += StartDraw;
        base.BeforeStart();
    }

    public override async UniTask Execute()
    {
        await UniTask.WaitUntil(() => _startDraw);
    }

    public override void CompleteTask()
    {
        _whiteboardMarker.TouchedWhiteboard -= StartDraw;
        base.CompleteTask();
    }

    private void StartDraw() => _startDraw =  true;
}
