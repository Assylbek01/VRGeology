using Cysharp.Threading.Tasks;
using System;
using TaskSystem;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BigDreamLab
{
    public class ButtonClickTask : MonoBehaviourTask
    {
        [SerializeField] private Button button;
        [SerializeField] private bool affectInteractable;
        private bool isRaised;

        public override void BeforeStart()
        {
            base.BeforeStart();

            isRaised = false;

            if (affectInteractable)
                button.interactable = true;

            button.onClick.AddListener(OnClick);
        }

        public override async UniTask Execute()
        {
            await UniTask.WaitUntil(() => isRaised);
        }

        public override void CompleteTask()
        {
            if (affectInteractable)
                button.interactable = false;

            base.CompleteTask();
        }

        private void OnClick()
        {
            button.onClick.RemoveListener(OnClick);
            isRaised = true;
        }
    }
}