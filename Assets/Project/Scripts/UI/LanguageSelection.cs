using UnityEngine;

public class LanguageSelection : MonoBehaviour
{
    [SerializeField] private Canvas language;
    [SerializeField] private Canvas menu;
    [SerializeField] private LanguageButton[] buttons;

    private void Start()
    {
        foreach (LanguageButton button in buttons)
        {
            button.OnLanguageSelected += OpenMenu;
        }
    }

    private void OpenMenu()
    {
        PlayerPrefs.SetInt("language", 1);
        language.enabled = false;
        menu.enabled = true;
    }

    public void OpenLanguage(bool forced = false)
    {
        language.enabled = true;
        menu.enabled = false;

        if (!forced && PlayerPrefs.HasKey("language"))
            OpenMenu();
    }

    private void OnDestroy()
    {
        foreach (LanguageButton button in buttons)
        {
            button.OnLanguageSelected -= OpenMenu;
        }
    }
}
