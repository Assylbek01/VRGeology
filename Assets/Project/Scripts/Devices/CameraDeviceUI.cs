using UnityEngine;
using UnityEngine.UI;
public class CameraDeviceUI : MonoBehaviour
{
    [SerializeField] private CameraDevice cameraDevice;
    [SerializeField] private Image indicator;
    [SerializeField] private Sprite unknownPicture;
    [SerializeField] private Sprite validPicture;
    [SerializeField] private Sprite invalidPicture;

    private void Awake()
    {
        cameraDevice.OnUnknownTarget += SetUnknownPicture;
        cameraDevice.OnValidTarget += SetValidPicture;
        cameraDevice.OnInvalidTarget += SetInvalidPicture;
    }

    private void SetUnknownPicture()
    {
        indicator.sprite = unknownPicture;
    }

    private void SetValidPicture()
    {
        indicator.sprite = validPicture;
    }

    private void SetInvalidPicture()
    {
        indicator.sprite = invalidPicture;
    }

    private void OnDestroy()
    {

        cameraDevice.OnUnknownTarget -= SetUnknownPicture;
        cameraDevice.OnValidTarget -= SetValidPicture;
        cameraDevice.OnInvalidTarget -= SetInvalidPicture;
    }
}
