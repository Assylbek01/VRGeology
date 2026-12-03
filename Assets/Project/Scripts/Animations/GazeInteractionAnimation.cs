using UnityEngine;
using UnityEngine.UI;


namespace BigDreamLab
{
    public class GazeInteractionAnimation : MonoBehaviour
    {
        [SerializeField] private GazeInteractionProgress _progress;
        [SerializeField] private Image _progressBar;
        [SerializeField] private GameObject _eyeIcon;
        [SerializeField] private CheckAnimation _checkAnimation;

        private void OnEnable()
        {
            _progress.ProgressChanged += OnProgressChanged;
        }

        private void OnDisable()
        {
            _progress.ProgressChanged -= OnProgressChanged;
        }


        private void OnProgressChanged(float progress)
        {
            _progressBar.fillAmount = progress;
            
            if (progress >= 1)
            {
                _progressBar.fillAmount = 1f;
                _eyeIcon.SetActive(false);
                _checkAnimation.gameObject.SetActive(true);
                _checkAnimation.Animate();
                enabled = false;
            }
        }
    }
}