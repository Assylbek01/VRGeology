using Cysharp.Threading.Tasks;
using TaskSystem;
using UnityEngine;

public class UISocketTask : MonoBehaviourTask
{
    [SerializeField] private UISocket[] sockets;
    private int counter;

    public override void BeforeStart()
    {
        base.BeforeStart();

        foreach (UISocket socket in sockets)
        {
            socket.OnSelected += OnSelected;
        }
    }

    private void OnSelected(UISocket socket)
    {
        counter++;
        socket.OnSelected -= OnSelected;
    }

    public async override UniTask Execute()
    {
        await UniTask.WaitUntil(() => counter >= sockets.Length);
    }
}
