using Cysharp.Threading.Tasks;
using TaskSystem;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Kraken
{
    public enum InteractableTaskMode
    {
        SelectEnter,
        SelectExit,
        Activate,
        Deactivate
    }

    public class InteractableTask : MonoBehaviourTask
    {
        [SerializeField] private XRBaseInteractable _interactable;
        [SerializeField] private InteractableTaskMode _mode;
        private bool wasCalled;

        private void OnDestroy()
        {
            RemoveListener();
        }

        public override void BeforeStart()
        {
            wasCalled = false;
            AddListener();

            base.BeforeStart();
        }

        public override async UniTask Execute()
        {
            await UniTask.WaitUntil(() => wasCalled);
        }

        public override void CompleteTask()
        {
            RemoveListener();
            base.CompleteTask();
        }

        private void AddListener()
        {
            switch (_mode)
            {
                case InteractableTaskMode.SelectEnter:
                    _interactable.selectEntered.AddListener(OnSelectEntered);
                    break;
                case InteractableTaskMode.SelectExit:
                    _interactable.selectExited.AddListener(OnSelectExited);
                    break;
                case InteractableTaskMode.Activate:
                    _interactable.activated.AddListener(OnActivated);
                    break;
                case InteractableTaskMode.Deactivate:
                    _interactable.deactivated.AddListener(OnDeactivated);
                    break;
            }
        }

        private void RemoveListener()
        {
            switch (_mode)
            {
                case InteractableTaskMode.SelectEnter:
                    _interactable.selectEntered.RemoveListener(OnSelectEntered);
                    break;
                case InteractableTaskMode.SelectExit:
                    _interactable.selectExited.RemoveListener(OnSelectExited);
                    break;
                case InteractableTaskMode.Activate:
                    _interactable.activated.RemoveListener(OnActivated);
                    break;
                case InteractableTaskMode.Deactivate:
                    _interactable.deactivated.RemoveListener(OnDeactivated);
                    break;
            }
        }

        private void OnSelectEntered(SelectEnterEventArgs args)
        {
            wasCalled = true;
        }

        private void OnSelectExited(SelectExitEventArgs args)
        {
            wasCalled = true;
        }

        private void OnActivated(ActivateEventArgs args)
        {
            wasCalled = true;
        }

        private void OnDeactivated(DeactivateEventArgs args)
        {
            wasCalled = true;
        }
    }

    public enum InteractorTaskMode
    {
        SelectEnter,
        SelectExit
    }

    public class InteractorTask : MonoBehaviourTask
    {
        [SerializeField] private XRBaseInteractor _interactor;
        [SerializeField] private InteractorTaskMode _mode;
        private bool wasCalled;

        private void OnDestroy()
        {
            RemoveListener();
        }

        public override void BeforeStart()
        {
            wasCalled = false;
            AddListener();

            base.BeforeStart();
        }

        public override async UniTask Execute()
        {
            await UniTask.WaitUntil(() => wasCalled);
        }

        public override void CompleteTask()
        {
            RemoveListener();
            base.CompleteTask();
        }

        private void AddListener()
        {
            switch (_mode)
            {
                case InteractorTaskMode.SelectEnter:
                    _interactor.selectEntered.AddListener(OnSelectEntered);
                    break;
                case InteractorTaskMode.SelectExit:
                    _interactor.selectExited.AddListener(OnSelectExited);
                    break;
            }
        }

        private void RemoveListener()
        {
            switch (_mode)
            {
                case InteractorTaskMode.SelectEnter:
                    _interactor.selectEntered.RemoveListener(OnSelectEntered);
                    break;
                case InteractorTaskMode.SelectExit:
                    _interactor.selectExited.RemoveListener(OnSelectExited);
                    break;
            }
        }

        private void OnSelectEntered(SelectEnterEventArgs args)
        {
            wasCalled = true;
        }

        private void OnSelectExited(SelectExitEventArgs args)
        {
            wasCalled = true;
        }
    }
}
