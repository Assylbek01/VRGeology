using BigDreamLab;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Takeable : MonoBehaviour
{
    [SerializeField] private XRBaseInteractable interactable;
    [SerializeField] private ReturnableObject returnable;
    [SerializeField] private Outline outline;
    public Rigidbody Rgb => rgb;
    [SerializeField] private Rigidbody rgb;
    [SerializeField] private Collider[] colliders;
    public void Taken()
    {
        interactable.enabled = false;
        returnable.enabled = false;
        outline.enabled = false;
        rgb.isKinematic = true;

        foreach (Collider col in colliders)
            col.enabled = false;
    }
}
