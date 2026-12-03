using Cysharp.Threading.Tasks;

namespace TaskSystem
{
    public interface ITask
    {
        public TaskData Data { get; }
        public void BeforeStart();
        public async UniTask Execute() { }
        public void CompleteTask();
    }
}