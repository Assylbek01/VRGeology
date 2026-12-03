using BigDreamLab;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace TaskSystem
{
    public enum DisablingType
    {
        None,
        Enabled,
        Layers
    }

    public class SocketTask : MonoBehaviourTask
    {
        [SerializeField] private XRSocketInteractor socket;
        [SerializeField] private DisablingType disablingType;
        private bool didEnter = false;

        private void OnDestroy() => socket.selectEntered.RemoveListener(OnSelectEnter);

        public override void BeforeStart()
        {
            base.BeforeStart();

            didEnter = false;
            socket.selectEntered.AddListener(OnSelectEnter);

            socket.enabled = true;
            if(socket.TryGetComponent(out Collider collider)) collider.enabled = true;
        }

        public override async UniTask Execute()
        {
            await UniTask.WaitUntil(() => didEnter);
        }

        public override void CompleteTask()
        {
            socket.selectEntered.RemoveListener(OnSelectEnter);
            base.CompleteTask();
        }

        private void OnSelectEnter(SelectEnterEventArgs args)
        {
            didEnter = true;
            DisableInteractable(args);
        }

        private XRGrabInteractable lastInteractable;
        private void DisableInteractable(SelectEnterEventArgs args)
        {
            lastInteractable = args.interactableObject.transform.GetComponent<XRGrabInteractable>();
            if(disablingType == DisablingType.Enabled)
                InteractionsUtils.DisableInteractable(args);
            else
                InteractionsUtils.DisableInteractableViaLayers(args);
        }

        public void EnableInteractable()
        {
            if (!lastInteractable) return;

            if (disablingType == DisablingType.Enabled)
                InteractionsUtils.EnableInteractable(lastInteractable, socket);
            else
                InteractionsUtils.EnableInteractableViaLayers(lastInteractable, socket);
        }
    }
}
