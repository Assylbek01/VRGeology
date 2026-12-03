using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TaskSystem
{
    public class TimeWaiterTask : MonoBehaviourTask
    {
        [SerializeField] private float duration;

        public override async UniTask Execute()
        {
            await UniTask.WaitForSeconds(duration);
        }
    }
}