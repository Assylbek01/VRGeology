using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "Scenario", menuName = "Scriptable Objects/Scenario")]
public class Scenario : ScriptableObject
{
    [field: SerializeField] public string EnvironmentName { get; private set; }
    [field: SerializeField] public string ActiontName { get; private set; }

#if UNITY_EDITOR
    [field: SerializeField] public SceneAsset Environment { get; private set; }
    [field: SerializeField] public SceneAsset Action { get; private set; }

    private void OnValidate()
    {
        if (Environment)
            EnvironmentName = Environment.name;
        else
            EnvironmentName = string.Empty;

        if (Action)
            ActiontName = Action.name;
        else
            ActiontName = string.Empty;


        EditorUtility.SetDirty(this);
    }
#endif
}