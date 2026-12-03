using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace Kraken
{
    public class GasAnalyserUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _display;
        [SerializeField] private LocalizedString _gasConcentrationLabel;
        [SerializeField] private GasAnalyzer gasAnalyzer;

        private void Start()
        {
            gasAnalyzer.GasConcentrationChanged += OnGasAnalyzed;
        }

        private void OnDestroy()
        {
            gasAnalyzer.GasConcentrationChanged -= OnGasAnalyzed;
        }

        private void OnGasAnalyzed(float arg)
        {
            _display.text = $"{_gasConcentrationLabel.GetLocalizedString()}:<br>{arg}%";
        }
    }
}