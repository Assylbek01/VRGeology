using UnityEngine;
using UnityEngine.Localization.Settings;
using Zenject;

namespace BigDreamLab
{
    public class BootstrapInstaller : MonoInstaller
    {
        [SerializeField] private BlackoutService blackoutService;
        [SerializeField] private float sceneBlackoutDuration;

        private SceneLoaderService sceneLoader;
        public static DiContainer ContainerInstance { get; private set; }

        public override void InstallBindings()
        {
            ContainerInstance = Container;
            Container.Bind<BlackoutService>().FromInstance(blackoutService);

            BindSceneLoader();
            
            Container.Bind<EventBus>().FromInstance(new EventBus()).AsSingle();

            SetupLocalization();
        }

        private void BindSceneLoader()
        {
            var zenjectSceneLoader = Container.Resolve<ZenjectSceneLoader>();
            sceneLoader = new SceneLoaderService(blackoutService, sceneBlackoutDuration, zenjectSceneLoader);
            Container.Bind<SceneLoaderService>().FromInstance(sceneLoader).AsSingle();
        }

        private static void SetupLocalization()
        {
            if (PlayerPrefs.HasKey(("SelectedLocaleIndex")))
            {
                var index = PlayerPrefs.GetInt("SelectedLocaleIndex");
                LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[index];
            }
        }
    }
}