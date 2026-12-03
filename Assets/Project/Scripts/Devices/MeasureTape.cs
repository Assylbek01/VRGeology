using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class MeasureTape : MonoBehaviour
{
    [SerializeField] private XRBaseInteractable body;
    [SerializeField] private XRBaseInteractable grab;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private Transform colliderTransform;
    [SerializeField] private Transform headModel;
    [SerializeField] private Transform start;
    [SerializeField] private TextMeshProUGUI display;
    [SerializeField] private Rigidbody rb;
    private Vector3 straightedgeLocalPos;
    private bool isGrabbed = false;
    private bool isHolded = false;
    private float maxLength = 1000;
    private float length = 0;
    private float additionalLength = 0;
    [SerializeField] private float returnSpeed = 200f;
    private float grabLength = 0;
    private Vector3 grabbedPoint;

    private void Awake()
    {
        body.activated.AddListener(Hold);
        body.deactivated.AddListener(Release);

        grab.selectEntered.AddListener(HandleGrabbed);
        grab.selectExited.AddListener(ReturnStraightedge);

        straightedgeLocalPos = grab.transform.localPosition;
        length = lineRenderer.GetPosition(1).x;
        grabLength = grab.transform.localScale.x;
    }

    void Update()
    {
        if (isGrabbed)
        {
            Vector3 currentShift = start.InverseTransformPoint(grab.transform.position);

            additionalLength = currentShift.x - grabbedPoint.x;
            UpdateVisual();
        }
        else if (length > 0)
        {
            length = Mathf.MoveTowards(length, 0, isHolded ? 0 : returnSpeed * Time.deltaTime);
            UpdateVisual();
        }
    }

    private void HandleGrabbed(SelectEnterEventArgs args)
    {
        grabbedPoint = start.InverseTransformPoint(args.interactorObject.transform.position);
        isGrabbed = true;
    }

    private void ReturnStraightedge(SelectExitEventArgs args)
    {
        length += additionalLength;
        additionalLength = 0;
        grab.transform.localPosition = straightedgeLocalPos;
        grab.transform.rotation = transform.rotation;
        grab.transform.localScale = new Vector3(length * 0.01f + grabLength, 1, 1);
        isGrabbed = false;
    }

    private void Hold(ActivateEventArgs args)
    {
        isHolded = true;
    }

    private void Release(DeactivateEventArgs args)
    {
        isHolded = false;
    }

    private void UpdateVisual()
    {
        Vector3 size = new Vector3(Mathf.Clamp(length + additionalLength, 0, maxLength), 0, 0);
        if (size.x < 0)
            return;

        lineRenderer.SetPosition(1, size);
        colliderTransform.localScale = new Vector3(size.x, 1, 1);

        display.text = (size.x / 100f).ToString("0.00") + "m";

        Vector3 headPos = headModel.localPosition;
        headPos.x = size.x;
        headModel.localPosition = headPos;

        if (!isGrabbed)
            grab.transform.localScale = new Vector3(length * 0.01f + grabLength, 1, 1);
    }

    private void OnDestroy()
    {
        body.activated.RemoveListener(Hold);
        body.deactivated.RemoveListener(Release);

        grab.selectEntered.RemoveListener(HandleGrabbed);
        grab.selectExited.RemoveListener(ReturnStraightedge);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawSphere(transform.TransformPoint(rb.centerOfMass), 0.03f);
    }
#endif
}
