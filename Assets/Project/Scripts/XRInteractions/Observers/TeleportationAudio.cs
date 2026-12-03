using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Kraken.AudioSystem;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using Zenject;

namespace BigDreamLab
{
    public class TeleportationAudio : InteractorObserver
    {
        [Inject] private KrakenAudioSystem _audioSystem;
        [SerializeField] private AudioClip _audioClip;
        private BaseTeleportationInteractable _lastInteractable;

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            if (args.interactableObject.transform.TryGetComponent(out BaseTeleportationInteractable interactable))
            {
                if (_lastInteractable)
                {
                    _lastInteractable.teleporting.RemoveListener(OnTeleport);
                }

                _lastInteractable = interactable;
                interactable.teleporting.AddListener(OnTeleport);
            }
        }

        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            if (args.interactableObject.transform.TryGetComponent(out BaseTeleportationInteractable interactable))
            {
                RemoveListener();
            }
        }

        // OnSelectExit is called before "teleporting" being raised, so I have to wait before removing listener
        private async UniTask RemoveListener()
        {
            await UniTask.WaitForSeconds(0.5f);
            if (!_interactor.hasSelection)
            {
                _lastInteractable.teleporting.RemoveListener(OnTeleport);
            }
        }

        private void OnDestroy()
        {
            if (_lastInteractable)
                _lastInteractable.teleporting.RemoveListener((OnTeleport));
        }

        private void OnTeleport(TeleportingEventArgs arg)
        {
            _audioSystem.PlayOneShot(_audioClip, arg.teleportRequest.destinationPosition);
        }
    }
}