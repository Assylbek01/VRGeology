using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class Ladder : MonoBehaviour
{
    [SerializeField] private Transform anchor;
    [SerializeField] private Transform innerAnchor;
    [SerializeField] private Transform outerAnchor;
    [SerializeField] private Collider targetCollider;

    private void OnTriggerEnter(Collider other)
    {
        if (other == targetCollider)
            anchor.transform.position = outerAnchor.transform.position;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other == targetCollider)
            anchor.transform.position = innerAnchor.transform.position;
    }
}
