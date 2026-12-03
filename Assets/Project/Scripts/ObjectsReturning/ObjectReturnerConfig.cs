using UnityEngine;

namespace BigDreamLab
{
    [CreateAssetMenu(fileName = "ReturnableObjectConfig", menuName = "Scriptable Objects/Returnable Object Config")]
    public class ReturnableObjectConfig : ScriptableObject
    {
        [field: SerializeField] public float ReturnDistance { get; private set; } = 5f;
        [field: SerializeField] public float ReturnHeight { get; private set; } = 0.1f;
    }
}