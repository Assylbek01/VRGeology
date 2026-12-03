using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

namespace TaskSystem
{
    public abstract class MonoBehaviourTask : MonoBehaviour, ITask
    {
        [field: SerializeField] public TaskData Data { private set; get; } = new TaskData();
        [Space]
        [SerializeField] private List<ActivatableMonoBehaviour> _activatables;
        public List<ActivatableMonoBehaviour> Activatables => _activatables;


        public virtual void BeforeStart()
        {
            foreach (var activatable in _activatables)
                activatable.Activate();
        }

        public virtual async UniTask Execute() => throw new System.Exception("Execute is not implemented");

        public virtual void CompleteTask()
        {
            foreach (var activatable in _activatables)
                activatable.Deactivate();
        }

#if UNITY_EDITOR
        private void OnValidate() => Data.SetAudio();
#endif
    }
}