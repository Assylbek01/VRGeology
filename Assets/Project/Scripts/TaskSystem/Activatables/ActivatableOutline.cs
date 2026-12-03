using System;
using TaskSystem;
using UnityEngine;

namespace BigDreamLab
{
    public class ActivatableOutline : ActivatableMonoBehaviour
    {
        [SerializeField] private Outline outline;

        public override void Activate()
        {
            outline.enabled = true;
        }

        public override void Deactivate()
        {
            outline.enabled = false;
        }

        private void OnValidate()
        {
            if (!outline)
                outline = GetComponent<Outline>();
        }
    }
}