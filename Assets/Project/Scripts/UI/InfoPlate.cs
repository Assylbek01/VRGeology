using BigDreamLab.LocalizationSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace BigDreamLab
{
    /// <summary>
    /// Зелёная информационная плашка («Каркас целый…», «Калибровка пройдена…»).
    /// Появляется рядом с предметом и разворачивается к игроку.
    /// </summary>
    public class InfoPlate : MonoBehaviour
    {
        [SerializeField] private Popup _popup;
        [SerializeField] private LocalizableText _text;

        [Header("Позиция")]
        [Tooltip("Предмет, рядом с которым висит плашка. Пусто — плашка стоит на месте")]
        [SerializeField] private Transform _anchor;
        [SerializeField] private Vector3 _offset = new Vector3(0f, 0.25f, 0f);
        [SerializeField] private bool _faceCamera = true;

        private Transform _camera;

        public void Show(LocalizedString text)
        {
            if (text != null && !text.IsEmpty)
                _text.SetString(text);

            UpdatePose();
            _popup.Show();
        }

        public void Show() => _popup.Show();

        public void Hide() => _popup.Hide();

        private void LateUpdate() => UpdatePose();

        private void UpdatePose()
        {
            if (_anchor)
                transform.position = _anchor.position + _offset;

            if (!_faceCamera) return;

            if (!_camera && Camera.main) _camera = Camera.main.transform;
            if (!_camera) return;

            var direction = transform.position - _camera.position;
            if (direction.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }
    }
}
