using UnityEngine;

public class Researchable : MonoBehaviour
{
    [field: SerializeField] public bool ByLens = false;
    [field: SerializeField] public bool ByXRF = false;
    [field: SerializeField] public AdmixturesPreset AdmixturesPreset { get; set; }
    [field: SerializeField] public bool ByMeasureTape = false;
    [field: SerializeField] public float length;

}