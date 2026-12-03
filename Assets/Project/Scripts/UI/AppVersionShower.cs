using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class AppVersionShower : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI versionField;
    void Start()
    {
        versionField.text = "v" + Application.version;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (versionField == null)
            versionField = GetComponent<TextMeshProUGUI>();
    }
#endif
}
