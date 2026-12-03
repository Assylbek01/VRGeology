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
        if (interactable) interactable.enabled = false;
        if (returnable) returnable.enabled = false;
        if (outline) outline.enabled = false;
        if (rgb) rgb.isKinematic = true;

        if (colliders == null) return;
        foreach (Collider col in colliders)
            if (col) col.enabled = false;
    }
}
