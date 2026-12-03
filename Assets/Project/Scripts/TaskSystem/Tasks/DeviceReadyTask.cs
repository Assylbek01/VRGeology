using BigDreamLab;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TaskSystem
{
    /// <summary>
    /// Ждёт включения прибора (PoweredDevice) или окончания его загрузки
    /// (например, захвата спутников у GPS).
    /// </summary>
    public class DeviceReadyTask : MonoBehaviourTask
    {
        public enum WaitMode
        {
            PoweredOn,
            Ready
        }

        [SerializeField] private PoweredDevice _device;
        [SerializeField] private WaitMode _waitFor = WaitMode.Ready;

        public override async UniTask Execute()
        {
            await UniTask.WaitUntil(() => _waitFor == WaitMode.PoweredOn ? _device.IsOn : _device.IsReady);
        }
    }
}
