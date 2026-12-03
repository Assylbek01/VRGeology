using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace BigDreamLab
{
    public class SceneLoaderService
    {
        private float _blackoutDuration;
        private BlackoutService _blackout;
        private ZenjectSceneLoader _sceneLoader;

        public SceneLoaderService(BlackoutService blackout, float duration, ZenjectSceneLoader sceneLoader)
        {
            _blackoutDuration = duration;
            _blackout = blackout;
            _sceneLoader = sceneLoader;
        }

        public bool IsLoadingScene { get; private set; } = false;

        public async UniTask LoadScene(string environmentName, string actionName)
        {
            if (IsLoadingScene) return;

            IsLoadingScene = true;

            await _blackout.MoveWeight(1, _blackoutDuration);

            await _sceneLoader.LoadSceneAsync(environmentName, LoadSceneMode.Single);
            await _sceneLoader.LoadSceneAsync(actionName, LoadSceneMode.Additive);

            await _blackout.MoveWeight(0, _blackoutDuration);

            IsLoadingScene = false;
        }

        public async UniTask LoadScene(Scenario scenario)
        {
            if (IsLoadingScene) return;

            IsLoadingScene = true;

            await _blackout.MoveWeight(1, _blackoutDuration);

            await _sceneLoader.LoadSceneAsync(scenario.EnvironmentName, LoadSceneMode.Single);
            await _sceneLoader.LoadSceneAsync(scenario.ActiontName, LoadSceneMode.Additive);

            await _blackout.MoveWeight(0, _blackoutDuration);

            IsLoadingScene = false;
        }
    }
}