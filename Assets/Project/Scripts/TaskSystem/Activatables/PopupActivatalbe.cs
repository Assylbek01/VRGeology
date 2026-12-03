using TaskSystem;
using UnityEngine;

namespace BigDreamLab
{
    public enum PopupActionType
    {
        None,
        Show,
        Hide
    }

    public class PopupActivatalbe : ActivatableMonoBehaviour
    {
        [SerializeField] private Popup _popup;
        [SerializeField] private PopupActionType _onActivate;
        [SerializeField] private PopupActionType _onDeactivate;

        public override void Activate() => DoAction(_onActivate);
        public override void Deactivate() => DoAction(_onDeactivate);

        private void DoAction(PopupActionType type)
        {
            switch (type)
            {
                case PopupActionType.Show:
                    _popup.Show();
                    break;
                case PopupActionType.Hide:
                    _popup.Hide();
                    break;
            }
        }
    }
}