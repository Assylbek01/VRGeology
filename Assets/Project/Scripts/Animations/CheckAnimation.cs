using Cysharp.Threading.Tasks;
using UnityEngine;

namespace BigDreamLab
{
    public class CheckAnimation : MonoBehaviour
    {
        [SerializeField] private Popup _popupA;
        [SerializeField] private Popup _popupB;

        public async UniTask Animate()
        {
            _popupA.transform.localScale = _popupA.HidenScale;
            _popupB.transform.localScale = _popupB.HidenScale;
            _popupA.Show();
            await UniTask.WaitForSeconds(_popupA.ScaleChangingDuration);
            _popupB.Show();
        }
    }
}