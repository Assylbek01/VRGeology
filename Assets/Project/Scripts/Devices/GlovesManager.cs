using Kraken.AudioSystem;
using UnityEngine;
using Zenject;

public class GlovesManager : MonoBehaviour
{
    [SerializeField] private Renderer leftHandRenderer;
    [SerializeField] private Renderer rightHandRenderer;
    [SerializeField] private Renderer leftGloveRenderer;
    [SerializeField] private Renderer rightGloveRenderer;
    [SerializeField] private AudioClip wearSound;
    [Inject]
    private KrakenAudioSystem audioSystem;

    public void ShowGloves()
    {
        leftHandRenderer.enabled = false;
        rightHandRenderer.enabled = false;

        leftGloveRenderer.enabled = true;
        rightGloveRenderer.enabled = true;

        audioSystem.PlayOneShot(wearSound, transform.position);
    }
}
