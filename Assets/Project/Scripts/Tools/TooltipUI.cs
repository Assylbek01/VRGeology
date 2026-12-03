using UnityEngine;
using TMPro;

public class TooltipUI : MonoBehaviour
{
    // Статическая ссылка на единственный экземпляр
    public static TooltipUI Instance;

    [SerializeField] private TextMeshProUGUI tooltipText;

    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
            gameObject.SetActive(false);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static void ShowTooltip(Vector3 position, string text, Transform parent = null)
    {
        if (!Instance) return;

        if (parent != null)
        {
            Instance.transform.SetParent(parent, false);
            Instance.transform.rotation = parent.rotation;
        }

        Instance.transform.position = position;

        Instance.tooltipText.text = text;
        Instance.gameObject.SetActive(true);
    }

    public static void HideTooltip()
    {
        if (Instance == null) return;
        Instance.gameObject.SetActive(false);
    }
}