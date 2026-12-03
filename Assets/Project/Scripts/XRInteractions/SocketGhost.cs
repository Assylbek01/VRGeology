using TaskSystem;
using UnityEngine;

namespace BigDreamLab
{
    public class SocketGhost : ActivatableMonoBehaviour
    {
        public override void Activate() => gameObject.SetActive(true);
        public override void Deactivate() => gameObject.SetActive(false);
    }
}