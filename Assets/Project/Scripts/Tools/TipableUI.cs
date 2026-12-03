using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.EventSystems;

public class TipableUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private LocalizedString localizedString;

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Получаем точную мировую позицию, куда указывает луч
        Vector3 hitPoint = eventData.pointerCurrentRaycast.worldPosition;

        // Передаем эту точку и родительский элемент
        TooltipUI.ShowTooltip(hitPoint, localizedString.GetLocalizedString(), transform);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        TooltipUI.HideTooltip();
    }
}