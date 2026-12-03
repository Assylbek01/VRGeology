using UnityEngine;
using UnityEngine.Events;

public class SimpleTrigger : MonoBehaviour
{
    private Collider validCollider;
    public UnityEvent OnTriggerEntered;
    public UnityEvent OnTriggerExited;

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform == validCollider)
            OnTriggerEntered?.Invoke();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform == validCollider)
            OnTriggerExited?.Invoke();
    }
}
