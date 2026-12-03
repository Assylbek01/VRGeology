using TMPro;
using UnityEngine;

public class ElementAdmixtureUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI elementField;
    [SerializeField] private TextMeshProUGUI percentField;

    public void Initialize(ElementAdmixture element)
    {
        elementField.text = element.Name;
        percentField.text = element.Percent.ToString("F2");
    }
}
