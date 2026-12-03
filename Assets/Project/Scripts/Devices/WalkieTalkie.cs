using System;
using BigDreamLab;
using Kraken.AudioSystem;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using Zenject;

public class WalkieTalkie : InteractableObserver
{
    [SerializeField] private AudioClip activationSound;
    [SerializeField] private AudioClip deactivationSound;
    [Inject] private KrakenAudioSystem krakenAudioSystem;

    public event Action OnWalkieTalkieActivated;
    public event Action OnWalkieTalkieDeactivated;

    protected override void OnActivated(ActivateEventArgs arg0)
    {
        krakenAudioSystem.PlayOneShot(activationSound, transform);
        OnWalkieTalkieActivated?.Invoke();
    }

    protected override void OnDeactivated(DeactivateEventArgs arg0)
    {
        krakenAudioSystem.PlayOneShot(deactivationSound, transform);
        OnWalkieTalkieDeactivated?.Invoke();
    }
}
