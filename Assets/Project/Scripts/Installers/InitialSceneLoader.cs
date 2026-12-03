using UnityEngine;
using Zenject;

namespace BigDreamLab
{
    public class InitialSceneLoader : MonoBehaviour
    {
        [SerializeField] private string _environment;
        [SerializeField] private string _action;

        [Inject] private SceneLoaderService _sceneLoader;

        private void Start()
        {
            _sceneLoader.LoadScene(_environment, _action);
        }
    }
}