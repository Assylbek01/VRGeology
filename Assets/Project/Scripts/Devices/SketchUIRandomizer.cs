using UnityEngine;

public class SketchUIRandomizer : MonoBehaviour
{
    [SerializeField] private SketchUI sketchUI;
    [SerializeField] private SketchType[] types;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!sketchUI)
            sketchUI = GetComponent<SketchUI>();
    }
#endif

    private void Start()
    {
        sketchUI.SetType(types[Random.Range(0, types.Length)]);
    }
}
