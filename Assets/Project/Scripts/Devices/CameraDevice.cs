using System;
using BigDreamLab;
using Kraken.AudioSystem;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using Zenject;

public class CameraDevice : InteractableObserver
{
    [SerializeField] private Camera deviceCamera;
    [SerializeField] private AudioClip shutterSound;
    [SerializeField] private AudioClip wrongSound;
    [Inject]
    private KrakenAudioSystem audioSystem;
    private Transform target;
    private bool isActive = false;
    private bool isVisible = false;
    private Plane[] cameraFrustum;
    public event Action OnUnknownTarget;
    public event Action OnValidTarget;
    public event Action OnInvalidTarget;
    public event Action OnPictureTaken;

    private void Update()
    {
        if (!isActive || !target)
            return;

        cameraFrustum = GeometryUtility.CalculateFrustumPlanes(deviceCamera);

        Collider targetCollider = target.GetComponent<Collider>();

        bool localIsVisible;
        if (targetCollider)
        {
            localIsVisible = GeometryUtility.TestPlanesAABB(cameraFrustum, targetCollider.bounds);
        }
        else
        {
            Vector3 screenPoint = deviceCamera.WorldToViewportPoint(target.position);
            localIsVisible = screenPoint.z > 0 && screenPoint.x > 0 && screenPoint.x < 1 && screenPoint.y > 0 && screenPoint.y < 1;
        }

        if (localIsVisible != isVisible)
        {
            isVisible = localIsVisible;

            if (isVisible)
                OnValidTarget?.Invoke();
            else
                OnInvalidTarget?.Invoke();
        }
    }

    protected override void OnActivated(ActivateEventArgs arg0)
    {
        if (isActive && isVisible)
        {
            OnPictureTaken?.Invoke();
            audioSystem.PlayOneShot(shutterSound, transform.position);
        }
        else
            audioSystem.PlayOneShot(wrongSound, transform.position);
    }

    public void Activate()
    {
        if (target)
            OnInvalidTarget?.Invoke();
        else
            OnUnknownTarget?.Invoke();

        isActive = true;
        isVisible = false;
    }

    public void Deactivate()
    {
        OnUnknownTarget?.Invoke();
        isActive = false;
        isVisible = false;
        target = null;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        isVisible = false;
        OnInvalidTarget?.Invoke();
    }
}
