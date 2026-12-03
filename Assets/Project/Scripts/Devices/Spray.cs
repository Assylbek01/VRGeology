using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Spray : MonoBehaviour
{
    [SerializeField] private XRGrabInteractable body;
    [SerializeField] private Transform head;
    [SerializeField] private ParticleSystem sprayPS;
    [SerializeField] private float sprayDistance = 0.15f;
    [SerializeField] private TextMeshProUGUI debugField;

    public bool IsSpraying => isSpraying;
    private bool isSpraying = false;
    private int defaultLayerMask = 1 << 0;


    private void Awake()
    {
        body.activated.AddListener(StartSpraying);
        body.deactivated.AddListener(StopSpraying);
    }

    private void OnDestroy()
    {
        body.activated.RemoveListener(StartSpraying);
        body.deactivated.RemoveListener(StopSpraying);
    }

    private void Update()
    {
        if (isSpraying)
        {

            Ray ray = new Ray(head.position, head.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, sprayDistance, defaultLayerMask, QueryTriggerInteraction.Ignore))
            {
                if (hit.transform.TryGetComponent(out Sprayable sprayable))
                {
                    sprayable.PaintAtUV(hit.textureCoord);
                    debugField.text = "Painting " + sprayable.name + " at UV: " + hit.textureCoord;
                }
            }
            else
            {
                debugField.text = "Spraying";
            }
        }
    }

    private void StartSpraying(ActivateEventArgs args)
    {
        debugField.text = "Spraying";
        isSpraying = true;
        sprayPS.Play();
    }

    private void StopSpraying(DeactivateEventArgs args)
    {
        debugField.text = "Not Spraying";
        isSpraying = false;
        sprayPS.Stop();
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawRay(head.position, head.forward * sprayDistance);
    }
#endif
}