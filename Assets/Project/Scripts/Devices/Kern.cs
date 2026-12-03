using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Kern : MonoBehaviour
{
    [SerializeField] private XRBaseInteractable interactable;
    [SerializeField] private Rigidbody rb;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!interactable)
            interactable = GetComponent<XRBaseInteractable>();

        if (!rb)
            rb = GetComponent<Rigidbody>();
    }
#endif

    private void OnEnable()
    {
        interactable.selectEntered.AddListener(Selected);
    }

    private void Selected(SelectEnterEventArgs args)
    {
        rb.freezeRotation = false;
        rb.constraints = RigidbodyConstraints.None;
    }

    void OnDisable()
    {
        interactable.selectEntered.RemoveListener(Selected);
    }

}
