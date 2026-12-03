using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace BigDreamLab
{
    public class InteractionsUtils
    {
        public static void EnableInteractable(XRBaseInteractable interactable, XRBaseInteractor interactor)
        {
            var interactableTr = interactable.transform;
            interactableTr.parent = null;
            var interactorTr = interactor.transform;

            interactableTr.GetComponent<Rigidbody>().isKinematic = false;
            var grabbableColliders = interactable.colliders;
            foreach (Collider collider in grabbableColliders)
                collider.enabled = true;

            interactable.enabled = true;
            interactor.enabled = true;

            var interactorCollider = interactorTr.GetComponent<Collider>();
            if (interactorCollider != null) interactorCollider.enabled = true;

            if(interactor.TryGetComponent(out InteractorAudio interactorAudio))
                interactorAudio.enabled = false;

            interactor.interactionManager.SelectEnter((IXRSelectInteractor)interactor, (IXRSelectInteractable)interactable);

            if (interactorAudio != null) interactorAudio.enabled = true;
        }

        public static void DisableInteractable(SelectEnterEventArgs args)
        {
            var interactableTr = args.interactableObject.transform;
            var interactable = interactableTr.GetComponent<XRBaseInteractable>();
            var interactorTr = args.interactorObject.transform;

            foreach (Collider collider in args.interactableObject.colliders)
                collider.enabled = false;

            interactable.enabled = false;
            interactorTr.GetComponent<XRBaseInteractor>().enabled = false;

            var interactorCollider = interactorTr.GetComponent<Collider>();

            if (interactorCollider != null) interactorCollider.enabled = false;

            interactableTr.SetParent(interactorTr, true);
            interactableTr.GetComponent<Rigidbody>().isKinematic = true;

            PoseObject(args);
        }

        private static void PoseObject(SelectEnterEventArgs args)
        {
            var interactableTr = args.interactableObject.transform;

            var interactableAttach = args.interactableObject.GetAttachTransform(args.interactorObject);
            var interactorAttach = args.interactorObject.GetAttachTransform(args.interactableObject);

            var positionOffset = interactableAttach.position - interactableTr.position;
            var rotationOffset = Quaternion.Inverse(interactableTr.rotation) * interactableAttach.rotation;

            interactableTr.position = interactorAttach.position - (rotationOffset * positionOffset);
            interactableTr.rotation = interactorAttach.rotation * Quaternion.Inverse(rotationOffset);
        }

        public static void DisableInteractableViaLayers(SelectEnterEventArgs args)
        {
            var baseInteractable = args.interactableObject.transform.GetComponent<XRBaseInteractable>();
            baseInteractable.interactionLayers = InteractionLayerMask.NameToLayer("NotInteractable") + 1;
            var interactor = args.interactorObject.transform.GetComponent<XRBaseInteractor>();
            interactor.interactionLayers = InteractionLayerMask.NameToLayer("NotInteractable") + 1;
        }

        public static void EnableInteractableViaLayers(XRBaseInteractable interactable, XRBaseInteractor interactor)
        {
            Debug.Log(InteractionLayerMask.NameToLayer("Default"));
            interactable.interactionLayers = InteractionLayerMask.NameToLayer("Default") + 1;
            interactor.interactionLayers = InteractionLayerMask.NameToLayer("Default") + 1;
        }
    }
}
