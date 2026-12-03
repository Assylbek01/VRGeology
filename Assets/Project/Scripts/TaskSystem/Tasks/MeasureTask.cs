using Cysharp.Threading.Tasks;
using TaskSystem;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class MeasureTask : MonoBehaviourTask
{
    [SerializeField] private XRSocketInteractor socket;
    [SerializeField] private Detector detector;
    [SerializeField] private float duration;
    private bool isHookedUp;
    private bool inDetector;

    public override void BeforeStart()
    {
        base.BeforeStart();

        socket.selectEntered.AddListener(HookedUp);
        socket.selectExited.AddListener(UnHooked);

        detector.OnActivated += HandleActivated;
        detector.OnActivated += HandleDeactivated;
    }

    private void HookedUp(SelectEnterEventArgs args)
    {
        isHookedUp = true;
        detector.gameObject.SetActive(true);
    }
    private void UnHooked(SelectExitEventArgs args)
    {
        isHookedUp = false;
        detector.gameObject.SetActive(false);
    }

    private void HandleActivated()
    {
        inDetector = true;
    }

    private void HandleDeactivated()
    {
        inDetector = false;
    }

    public async override UniTask Execute()
    {
        float time = 0f;

        while (time < duration)
        {
            if (isHookedUp && inDetector)
                time += Time.deltaTime;
            else
                time = 0f;

            await UniTask.Yield();
        }
    }

    public override void CompleteTask()
    {
        base.CompleteTask();

        socket.selectEntered.RemoveListener(HookedUp);
        detector.OnActivated -= HandleActivated;
        detector.OnActivated -= HandleDeactivated;
    }

}
