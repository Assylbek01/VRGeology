using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace BigDreamLab
{
    public class GazeInteractionProgress : InteractableObserver
    {
        private float _progress;

        public float Progress
        {
            get => _progress;
            private set
            {
                _progress = value;
                ProgressChanged?.Invoke(value);
            }
        }

        public event Action<float> ProgressChanged;
        protected override void OnHoverEnter(HoverEnterEventArgs args)
        {
            if (args.interactorObject.transform.TryGetComponent(out XRGazeInteractor gazeInteractor))
                AnimateProgress(gazeInteractor);
        }

        private async UniTask AnimateProgress(XRGazeInteractor gazeInteractor)
        {
            var time = 0f;
            var timeToSelect = interactable.overrideGazeTimeToSelect ? interactable.gazeTimeToSelect : gazeInteractor.hoverTimeToSelect;
            
            while (interactable.IsHovered(gazeInteractor) && time < timeToSelect)
            {
                time += Time.deltaTime;
                Progress = time / timeToSelect;
                await UniTask.NextFrame();
            }

            if (time >= timeToSelect)
                Progress = 1f;
            else
                Progress = 0f;
        }
    }
}