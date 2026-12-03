using BigDreamLab;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ScenarioLoaderButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Scenario scenario;
    [SerializeField] private bool loadBySceneName;

    [SerializeField] private string environmentName;

    [SerializeField] private string actionName;

    [Inject] private SceneLoaderService sceneLoader;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!button)
            button = GetComponent<Button>();

        if (loadBySceneName)
        {
            environmentName = scenario.Environment.name;
            actionName = scenario.Action.name;

            if (TryGetComponent(out SceneLoaderButton sceneLoaderButton))
                sceneLoaderButton.SetNames(scenario.Environment.name, scenario.Action.name);
        }
        else
        {
            environmentName = "";
            actionName = "";
        }
    }
#endif

    private void OnEnable() => button.onClick.AddListener(LoadScene);
    private void OnDisable() => button.onClick.RemoveListener(LoadScene);
    private async void LoadScene()
    {
        if (loadBySceneName)
            await sceneLoader.LoadScene(environmentName, actionName);
        else
            await sceneLoader.LoadScene(scenario);
    }
}
