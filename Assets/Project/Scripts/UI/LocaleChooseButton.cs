using System;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace BigDreamLab
{
    public class LocaleChooseButton : MonoBehaviour
    {
        [SerializeField] private Locale _locale;

        private void Start()
        { 
            GetComponent<Button>().onClick.AddListener(OnClick);
        }

        private void OnDestroy()
        {
            GetComponent<Button>().onClick.RemoveListener(OnClick);
        }

        private void OnClick()
        {
            LocalizationSettings.SelectedLocale = _locale;
            PlayerPrefs.SetInt("SelectedLocaleIndex", LocalizationSettings.AvailableLocales.Locales.IndexOf(_locale));
        }
    }
}