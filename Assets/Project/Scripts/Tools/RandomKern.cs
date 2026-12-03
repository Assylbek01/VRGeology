using System;
using UnityEngine;

public class RandomKern : MonoBehaviour
{
    [SerializeField] private Researchable researchable;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private KernPreset[] kernPresets;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!researchable)
            researchable = GetComponent<Researchable>();

        if (!meshRenderer)
            meshRenderer = GetComponent<MeshRenderer>();
    }
#endif

    private void Awake()
    {
        int index = UnityEngine.Random.Range(0, kernPresets.Length);
        KernPreset preset = kernPresets[index];

        if (researchable)
            researchable.AdmixturesPreset = preset.admixturesPreset;
        if (meshRenderer)
            meshRenderer.material = preset.material;

        Destroy(this);
    }
}

[Serializable]
public class KernPreset
{
    [field: SerializeField] public AdmixturesPreset admixturesPreset { get; private set; }
    [field: SerializeField] public Material material { get; private set; }
}
