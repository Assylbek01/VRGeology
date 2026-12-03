using Cysharp.Threading.Tasks;
using TaskSystem;
using UnityEngine;

public class ActiveDetectorsTask : MonoBehaviourTask
{
    [SerializeField] private Detector[] detectors;
    [SerializeField] private float activeTimeDuration = 1;
    private int counter = 0;

    public override void BeforeStart()
    {
        base.BeforeStart();
        foreach (Detector detector in detectors)
        {
            detector.OnActivated += HandleActivation;
            detector.OnDeactivated += HandleDeactivation;
        }
    }

    public override async UniTask Execute()
    {
        int totalDetectors = detectors.Length;

        await UniTask.WaitUntil(() => counter == totalDetectors);

        float timer = 0f;
        while (timer < activeTimeDuration)
        {
            if (counter < totalDetectors)
            {
                timer = 0f;
                await UniTask.WaitUntil(() => counter >= totalDetectors);
            }
            else
                timer += Time.deltaTime;

            await UniTask.Yield();
        }
    }

    public override void CompleteTask()
    {
        foreach (Detector detector in detectors)
        {
            detector.OnActivated -= HandleActivation;
            detector.OnDeactivated -= HandleDeactivation;
        }

        base.CompleteTask();
    }

    private void HandleActivation()
    {
        counter++;
    }

    private void HandleDeactivation()
    {
        counter--;
    }
}
