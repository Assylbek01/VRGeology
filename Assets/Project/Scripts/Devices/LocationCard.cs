using TMPro;
using UnityEngine;

public class LocationCard : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI numberText;
    [SerializeField] private TextMeshProUGUI locationText;

    public void SetNumber(int number)
    {
        numberText.text = $"№ {number}";
    }

    public void SetCoordinates(Vector2 coordinates)
    {
        locationText.text = $"Location: {coordinates.x}, {coordinates.y}";
    }
}
