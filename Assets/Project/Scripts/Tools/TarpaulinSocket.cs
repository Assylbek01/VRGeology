using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class TarpaulinSocket : XRSocketInteractor
{
    public override bool CanSelect(UnityEngine.XR.Interaction.Toolkit.Interactables.IXRSelectInteractable interactable)
    {
        return base.CanSelect(interactable) && IsTarpaulin(interactable.transform);
    }

    private bool IsTarpaulin(Transform tr)
    {
        if (tr.TryGetComponent(out Tarpaulin tarpaulin))
            return true;

        return false;
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (args.interactableObject.transform.TryGetComponent(out Tarpaulin tarpaulin) && enabled)
        {
            tarpaulin.Open();
        }
        base.OnSelectEntered(args);
    }
}
