using DG.Tweening;
using Kraken.AudioSystem;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Zenject;

public class Compass : MonoBehaviour
{
    [SerializeField] private XRGrabInteractable body;
    [SerializeField] private Transform arrow;
    [SerializeField] private Transform lid;
    [SerializeField] private Canvas canvas;
    [SerializeField] private TextMeshProUGUI field;
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;
    public Vector3 NorthDirection => northDirection;
    [SerializeField] private Vector3 northDirection = Vector3.forward;
    private float rotationSpeed = 5f;
    private Quaternion closedLidRot;
    private Quaternion openedLidRot;
    private float openTime = 0.5f;
    public float Azimuth => azimuth;
    private float azimuth;
    [Inject] private KrakenAudioSystem _audioSystem;


    private void Awake()
    {
        body.selectEntered.AddListener(OpenLid);
        body.selectExited.AddListener(CloseLid);

        closedLidRot = lid.localRotation;
        openedLidRot = closedLidRot * Quaternion.Euler(170f, 0f, 0f);
    }

    private void Update()
    {
        azimuth = GetAzimuth(northDirection);
        field.text = azimuth.ToString("0.0") + "°";

        UpdateArrowDirection(azimuth);
    }


    private float GetAzimuth(Vector3 northDir)
    {
        Vector3 worldNorth = new Vector3(northDir.x, 0f, northDir.z).normalized;

        Vector3 localNorth = transform.InverseTransformDirection(worldNorth);
        localNorth.y = 0f;

        if (localNorth.sqrMagnitude < 0.0001f)
            return 0f;

        float angle = Mathf.Atan2(localNorth.x, localNorth.z) * Mathf.Rad2Deg;
        if (angle < 0f) angle += 360f;

        return angle;
    }

    private void UpdateArrowDirection(float targetY)
    {
        Vector3 currentLocalEuler = arrow.localEulerAngles;
        float newY = Mathf.LerpAngle(currentLocalEuler.y, targetY, Time.deltaTime * rotationSpeed);

        arrow.localRotation = Quaternion.Euler(0f, newY, 0f);
    }

    private void OpenLid(SelectEnterEventArgs args)
    {
        _audioSystem.PlayOneShot(openSound, transform);
        lid.DOLocalRotateQuaternion(openedLidRot, openTime)
           .SetEase(Ease.OutCubic).OnComplete(() => canvas.gameObject.SetActive(true));
    }

    private void CloseLid(SelectExitEventArgs args)
    {
        canvas.gameObject.SetActive(false);
        lid.DOLocalRotateQuaternion(closedLidRot, openTime)
           .SetEase(Ease.InCubic).OnComplete(() =>
        _audioSystem.PlayOneShot(closeSound, transform));
    }

    public void WriteDownAzimuth(TextMeshProUGUI targetField)
    {
        azimuth = GetAzimuth(northDirection);
        targetField.text = azimuth.ToString("0.0") + "°";
    }

    private void OnDestroy()
    {
        body.selectEntered.RemoveListener(OpenLid);
        body.selectExited.RemoveListener(CloseLid);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Vector3 start = transform.position;

        Vector3 dir = northDirection.normalized;

        Gizmos.DrawLine(start, start + dir);
    }
#endif
}
