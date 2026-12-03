using Cysharp.Threading.Tasks;
using TaskSystem;
using UnityEngine;

namespace BigDreamLab
{
    public class PopupTranslater : ActivatableMonoBehaviour
    {
        [SerializeField] private Popup _popup;
        [SerializeField] private Transform _targetPosition;

        public override void Activate()
        {
            SetPosAndRotAsync(_targetPosition);
        }

        private async UniTask SetPosAndRotAsync(Transform targetPosition)
        {
            _popup.Hide();
            await UniTask.WaitForSeconds(_popup.ScaleChangingDuration);
            _popup.transform.SetParent(_targetPosition);
            _popup.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            _popup.Show();
        }
    }
}