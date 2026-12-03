using BigDreamLab;
using TaskSystem;
using UnityEngine;

public class TransformMatchVisual : MonoBehaviour
{
    [SerializeField] private TransformMatchListenerTask listenerTask;
    [SerializeField] private ActivatableObjects activatableObjects;

    private void OnEnable()
    {
        listenerTask.OnMatchFound += HandleMatchFound;
        listenerTask.OnMatchLost += HandleMatchLost;
    }

    private void OnDisable()
    {
        listenerTask.OnMatchFound -= HandleMatchFound;
        listenerTask.OnMatchLost -= HandleMatchLost;
    }

    private void HandleMatchFound()
    {
        activatableObjects.Activate();
    }

    private void HandleMatchLost()
    {
        activatableObjects.Deactivate();
    }
}
