using TMPro;
using UnityEngine;

public class GPSDeviceUI : MonoBehaviour
{
    [SerializeField] private GPSDevice device;
    [SerializeField] private TextMeshProUGUI latText;
    [SerializeField] private TextMeshProUGUI longText;
    [SerializeField] private TextMeshProUGUI elevText;

    private void Awake()
    {
        device.OnCoordinatesUpdated += UpdateText;
    }

    private void UpdateText(float latitude, float longitude, float elevation)
    {
        latText.text = $"{latitude:F4}";
        longText.text = $"{longitude:F4}";
        elevText.text = $"{elevation:F1} m";
    }

    private void OnDestroy()
    {
        device.OnCoordinatesUpdated -= UpdateText;
    }
}
