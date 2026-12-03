using System;
using Kraken.AudioSystem;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Zenject;

public class MeasureTapeSimple : MonoBehaviour
{
    [SerializeField] private XRBaseInteractable body;
    [SerializeField] private XRBaseInteractable grab;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private TextMeshProUGUI display;
    [SerializeField] private AudioClip assembledSound;
    [SerializeField] private AudioClip tautedSound;
    [Inject] private KrakenAudioSystem krakenAudioSystem;
    private Vector3 startPos;
    private bool updateVisual = false;
    private float lastCheckTime;
    private float lastDistance;
    public event Action<float> OnValueChanged;

    private void Awake()
    {
        startPos = grab.transform.localPosition;

        grab.selectEntered.AddListener(GrabSelected);
        grab.selectExited.AddListener(GrabReleased);
        body.activated.AddListener(BodyActivated);
        body.selectExited.AddListener(BodyReleased);
    }

    void Update()
    {
        if (updateVisual)
            UpdateVisual();
    }

    private void UpdateVisual()
    {
        Vector3 targetPos = lineRenderer.transform.InverseTransformPoint(grab.transform.position);
        Debug.Log(targetPos);
        float currentDistance = (lineRenderer.transform.position - grab.transform.position).magnitude; // в метрах
        lineRenderer.SetPosition(1, targetPos);
        grab.transform.rotation = body.transform.rotation;

        OnValueChanged?.Invoke(currentDistance);

        display.text = currentDistance.ToString("0.00") + "m";

        // Проверяем разницу за последнюю секунду
        if (Time.time - lastCheckTime >= 1f)
        {
            float delta = currentDistance - lastDistance;
            if (delta >= 0.3f)
                krakenAudioSystem.PlayOneShot(tautedSound);

            lastCheckTime = Time.time;
            lastDistance = currentDistance;
        }
    }

    private void GrabSelected(SelectEnterEventArgs args)
    {
        updateVisual = true;
    }
    private void GrabReleased(SelectExitEventArgs args)
    {
        grab.transform.parent = null;
    }

    private void BodyActivated(ActivateEventArgs args)
    {
        grab.transform.parent = body.transform;
        grab.transform.localPosition = startPos;
        grab.transform.localRotation = Quaternion.identity;
        Vector3 targetPos = lineRenderer.transform.InverseTransformPoint(grab.transform.position);
        lineRenderer.SetPosition(1, targetPos);
        updateVisual = false;

        display.text = "0m";

        krakenAudioSystem.PlayOneShot(assembledSound);
    }

    private void BodyReleased(SelectExitEventArgs args)
    {
        grab.interactionManager.SelectExit(grab.firstInteractorSelecting, grab);
        BodyActivated(null);
    }

    private void OnDestroy()
    {
        grab.selectEntered.RemoveListener(GrabSelected);
        grab.selectExited.RemoveListener(GrabReleased);
        body.activated.RemoveListener(BodyActivated);
        body.selectExited.RemoveListener(BodyReleased);

    }
}
