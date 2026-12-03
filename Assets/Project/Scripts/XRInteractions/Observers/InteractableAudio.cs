using Kraken.AudioSystem;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using Zenject;

namespace BigDreamLab
{
    public class InteractableAudio : InteractableObserver
    {
        [Inject]
        private KrakenAudioSystem _audioSystem;

        [SerializeField] private AudioClip _selectEnterClip;
        [SerializeField] private AudioClip _selectExitClip;

        protected override void OnSelectEntered(SelectEnterEventArgs arg0)
        {
            if (_selectEnterClip)
                _audioSystem.PlayOneShot(_selectEnterClip, transform.position, 1f);
        }

        protected override void OnSelectExited(SelectExitEventArgs arg0)
        {
            if (_selectExitClip)
                _audioSystem.PlayOneShot(_selectExitClip, transform.position, 1f);
        }
    }
}