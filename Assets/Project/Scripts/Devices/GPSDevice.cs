using System;
using TMPro;
using UnityEngine;

public class GPSDevice : MonoBehaviour
{
    public static GPSDevice Instance = null;
    [SerializeField] private Vector3 currentValue;
    private Vector3 shift;
    private float latitude;
    private float longitude;
    private float elevation;
    public Action<float, float, float> OnCoordinatesUpdated;

    private void Awake()
    {
        Instance = this;
        shift = currentValue - transform.position;
        enabled = false;
    }

    private void Update()
    {
        UpdateCoordinates();
    }

    public (float latitude, float longitude, float elevation) GetCoordinates()
    {
        UpdateCoordinates();
        return (latitude, longitude, elevation);
    }

    private void UpdateCoordinates()
    {
        Vector3 position = transform.position;
        position += shift;

        latitude = position.z;
        longitude = position.x;
        elevation = position.y;

        OnCoordinatesUpdated?.Invoke(latitude, longitude, elevation);
    }
}
