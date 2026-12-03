using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace BigDreamLab.LocalizationSystem
{
    public class LocalizableText : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI display;
        [field: SerializeField] public LocalizedString LocalizedString { get; private set; }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!display) display = GetComponent<TextMeshProUGUI>();

        }
#endif

        public void SetString(LocalizedString localization)
        {
            LocalizedString = localization;
            Localize();
        }

        private void OnEnable()
        {
            if (LocalizedString != null)
                Localize();

            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;
        }

        private void OnDisable()
        {
            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;
        }

        private void OnSelectedLocaleChanged(Locale obj) => Localize();


        private void Localize()
        {
            if (LocalizedString.TableEntryReference.KeyId != 0)
                display.text = LocalizedString.GetLocalizedString();
        }
    }
}