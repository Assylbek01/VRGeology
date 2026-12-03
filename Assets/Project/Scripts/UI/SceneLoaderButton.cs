using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Zenject;

namespace BigDreamLab
{
    public class SceneLoaderButton : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private string _environment;
        [SerializeField] private string _action;

        [Inject] private SceneLoaderService _sceneLoader;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!_button)
                _button = GetComponent<Button>();
        }
#endif
        private void OnEnable() => _button.onClick.AddListener(LoadScene);
        private void OnDisable() => _button.onClick.RemoveListener(LoadScene);
        private void LoadScene() => _sceneLoader.LoadScene(_environment, _action);

        public void SetNames(string environment, string action)
        {
            _environment = environment;
            _action = action;
        }
    }

}