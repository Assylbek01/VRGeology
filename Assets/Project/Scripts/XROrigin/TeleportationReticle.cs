using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

public class TeleportationReticle : MonoBehaviour
{
    [SerializeField] private float _sizingSpeed;
    [SerializeField] private Vector3 _targetSize;
    [SerializeField] private DecalProjector _decalProjector;

    private void OnEnable()
    {
        _decalProjector.size = new Vector3(0, 0, 0.3f);
        MoveSize();
    }

    private async UniTask MoveSize()
    {
        bool sizeMatch = Vector3.Distance(_decalProjector.size, _targetSize) < float.Epsilon; 
        while (enabled && !sizeMatch)
        {
            _decalProjector.size = Vector3.MoveTowards(_decalProjector.size, _targetSize, _sizingSpeed * Time.deltaTime);
            sizeMatch = Vector3.Distance(_decalProjector.size, _targetSize) < float.Epsilon;
            await UniTask.NextFrame();
        }
    }
}
