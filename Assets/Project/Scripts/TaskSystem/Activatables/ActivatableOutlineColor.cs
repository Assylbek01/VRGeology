using TaskSystem;
using UnityEngine;

namespace BigDreamLab
{
    /// <summary>
    /// Включает обводку нужного цвета. По умолчанию зелёная и остаётся после завершения задачи —
    /// так отмечается пройденный этап (журнал подписан, место на полке пустое и т.п.).
    /// </summary>
    public class ActivatableOutlineColor : ActivatableMonoBehaviour
    {
        [SerializeField] private Outline _outline;
        [SerializeField] private Color _color = new Color(0.2f, 0.85f, 0.3f);
        [SerializeField] private bool _disableOnDeactivate;

        public override void Activate()
        {
            _outline.OutlineColor = _color;
            _outline.enabled = true;
        }

        public override void Deactivate()
        {
            if (_disableOnDeactivate)
                _outline.enabled = false;
        }

        private void OnValidate()
        {
            if (!_outline) _outline = GetComponent<Outline>();
        }
    }
}
