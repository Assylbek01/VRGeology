using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using System;

public class LanguageButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private int localizationIndex;
    public event Action OnLanguageSelected;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!button) button = GetComponent<Button>();
    }
#endif

    private void Start() => button.onClick.AddListener(OnClick);
    private void OnDestroy() => button.onClick.RemoveListener(OnClick);
    private void OnClick()
    {
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[localizationIndex];
        OnLanguageSelected?.Invoke();
        Debug.Log(LocalizationSettings.SelectedLocale);
    }

    public static Locale GetLocaleByCode(string code)
    {
        foreach (var locale in LocalizationSettings.AvailableLocales.Locales)
        {
            if (locale.Identifier.Code == code)
                return locale;
        }

        Debug.LogWarning($"Locale with code '{code}' not found.");
        return null;
    }
}
