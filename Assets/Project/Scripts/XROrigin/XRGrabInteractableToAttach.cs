using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class XRGrabInteractableToAttach : XRGrabInteractable
{
    public Transform leftAttachTransform;
    public Transform rightAttachTransform;

    protected override void OnSelectEntering(SelectEnterEventArgs args)
    {
        if (args.interactorObject.transform.TryGetComponent(out HandMarker marker))
        {
            if (marker.Side == HandMarker.SideEnum.Left)
                attachTransform = leftAttachTransform;
            else if (marker.Side == HandMarker.SideEnum.Right)
                attachTransform = rightAttachTransform;
        }
        else
            Debug.Log($"Unknown interactor: {args.interactorObject.transform.name}");

        base.OnSelectEntering(args);
    }

}
