using UnityEngine;
using Cysharp.Threading.Tasks;

namespace TaskSystem
{
    public enum FloatComparingMode
    {
        WaitForEqualOrMore,
        WaitForEqualOrLess,
        WaitForDelta
    }

    public class FloatComparerTask : MonoBehaviourTask
    {
        [SerializeField] protected FloatComparingMode _mode;
        [SerializeField] private float targetValue;
        private float initialValue;
        public virtual float Value { get; }

        public override void BeforeStart()
        {
            initialValue = Value;
            base.BeforeStart();
        }

        public override async UniTask Execute()
        {
            await UniTask.WaitUntil(DidCompleteTask);
        }

        private bool DidCompleteTask()
        {
            switch (_mode)
            {
                case FloatComparingMode.WaitForEqualOrMore:
                    return Value >= targetValue;
                case FloatComparingMode.WaitForEqualOrLess:
                        return Value <= targetValue;
                default:
                    return Mathf.Abs(initialValue - Value) >= targetValue;
            }
        }
    }
}
