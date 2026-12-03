using System;
using System.Collections.Generic;
using BigDreamLab;
using Cysharp.Threading.Tasks;
using Kraken.AudioSystem;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using Zenject;

namespace Kraken
{
    public class GasAnalyzer : InteractableObserver
    {
        public event Action<float> GasConcentrationChanged;
        public event Action<GasAnalyzable> GasAnalyzed;
        public event Action GasAnaylsingStopped;

        [Inject] private KrakenAudioSystem _audioSystem;
        [SerializeField] private AudioClip _analysedClip;
        [SerializeField] private Transform _analysingPosition;
        [SerializeField] private float _analysingRadius;

        private bool _isActive;
        private List<Collider> _analyzedColliders = new List<Collider>();
        protected override void OnActivated(ActivateEventArgs arg0)
        {
            _isActive = true;
            Analyse();
        }
        private async void Analyse()
        {
            while (_isActive)
            {
                var colliders = Physics.OverlapSphere(_analysingPosition.position, _analysingRadius);
                foreach (var coll in colliders)
                    CheckCollider(coll);
                
                await UniTask.WaitForFixedUpdate();
            }
        }
        
        private void CheckCollider(Collider collider)
        {
            if (_analyzedColliders.IndexOf(collider) > -1) return;
            if (!collider.TryGetComponent(out GasAnalyzable analysable)) return;
            if (!analysable.CanBeAnalysed) return;

            GasAnalyzed?.Invoke(analysable);
            GasConcentrationChanged?.Invoke(analysable.GasConcentration);
            analysable.Analyze(this);
            _audioSystem.PlayOneShot(_analysedClip, transform);
            
            _analyzedColliders.Add(collider);
        }

        protected override void OnDeactivated(DeactivateEventArgs arg0)
        {
            _isActive = false;
            GasAnaylsingStopped?.Invoke();
        }
    }
}
