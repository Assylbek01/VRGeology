using System;
using UnityEngine;

namespace Kraken
{
    public class GasAnalyzable : MonoBehaviour
    {
        [field: SerializeField] public float GasConcentration { get; set; }
        [field: SerializeField] public bool CanBeAnalysed { get; set; }
        public event Action<GasAnalyzer> Analyzed;

        public void Analyze(GasAnalyzer analyzer)
        {
            Analyzed?.Invoke(analyzer);
        }
    }
}
