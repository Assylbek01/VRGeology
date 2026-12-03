using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;


public class SocketWithTransformCheck : UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor
{
    [SerializeField] private List<Transform> validTransforms;
    [SerializeField] private bool disableOnSelect;
    public override bool CanSelect(UnityEngine.XR.Interaction.Toolkit.Interactables.IXRSelectInteractable interactable)
    {
        return base.CanSelect(interactable) && validTransforms.Contains(interactable.transform);
    }


    protected override void OnEnable()
    {
        base.OnEnable();

        if(disableOnSelect)
            selectEntered.AddListener(DisableInteractable);

    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if (disableOnSelect)
            selectEntered.RemoveListener(DisableInteractable);
    }

    private void DisableInteractable(SelectEnterEventArgs args)
    {
        args.interactableObject.transform.gameObject.SetActive(false);
    }
}
