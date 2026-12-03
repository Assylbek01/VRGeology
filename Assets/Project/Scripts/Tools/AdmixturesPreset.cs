using System;
using UnityEngine;

[CreateAssetMenu(fileName = "AdmixturesPreset", menuName = "SO/AdmixturesPreset")]
public class AdmixturesPreset : ScriptableObject
{
    [field: SerializeField] public ElementAdmixture[] Admixtures { get; private set; } = new ElementAdmixture[] { };
}

[Serializable]
public class ElementAdmixture
{
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public float Percent { get; private set; }
}
