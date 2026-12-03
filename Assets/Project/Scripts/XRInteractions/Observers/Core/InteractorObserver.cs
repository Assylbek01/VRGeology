using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace BigDreamLab
{
    public class InteractorObserver : MonoBehaviour
    {
        [SerializeField] protected XRBaseInteractor _interactor;

        protected virtual void OnEnable()
        {
            _interactor.selectEntered.AddListener(OnSelectEntered);
            _interactor.selectExited.AddListener(OnSelectExited);
        }

        private void OnDisable()
        {
            _interactor.selectEntered.RemoveListener(OnSelectEntered);
            _interactor.selectExited.RemoveListener(OnSelectExited);
        }

        protected virtual void OnSelectEntered(SelectEnterEventArgs arg0)
        {
            
        }
        protected virtual void OnSelectExited(SelectExitEventArgs arg0)
        {

        }

        private void OnValidate()
        {
            if(!_interactor) _interactor = GetComponent<XRBaseInteractor>();
        }
    }
}