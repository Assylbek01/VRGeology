using System;
using Cysharp.Threading.Tasks;
using Kraken.AudioSystem;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using Zenject;

namespace BigDreamLab
{
    /// <summary>
    /// Прибор с кнопкой питания: Trigger в руке включает его, затем идёт загрузка
    /// (экран «поиск спутников…» и т.п.), после чего прибор готов.
    /// Подходит для GPS-навигатора, XRF-анализатора, рации.
    /// </summary>
    public class PoweredDevice : InteractableObserver
    {
        [SerializeField] private float _bootDuration = 3f;

        [Header("Экраны (необязательно)")]
        [SerializeField] private GameObject _screenOff;
        [SerializeField] private GameObject _screenBooting;
        [SerializeField] private GameObject _screenReady;

        [Header("Звуки (необязательно)")]
        [SerializeField] private AudioClip _powerOnSound;
        [SerializeField] private AudioClip _readySound;

        [Header("События")]
        [SerializeField] private UnityEvent _poweredOn;
        [SerializeField] private UnityEvent _ready;

        [Inject] private KrakenAudioSystem _audioSystem;

        public bool IsOn { get; private set; }
        public bool IsReady { get; private set; }

        public event Action PoweredOn;
        public event Action Ready;

        private void Start() => ApplyScreens();

        protected override void OnActivated(ActivateEventArgs args) => PowerOn();

        public void PowerOn()
        {
            if (IsOn) return;

            IsOn = true;
            PlaySound(_powerOnSound);
            ApplyScreens();
            _poweredOn?.Invoke();
            PoweredOn?.Invoke();

            Boot().Forget();
        }

        private async UniTaskVoid Boot()
        {
            await UniTask.WaitForSeconds(_bootDuration, cancellationToken: this.GetCancellationTokenOnDestroy());

            IsReady = true;
            PlaySound(_readySound);
            ApplyScreens();
            _ready?.Invoke();
            Ready?.Invoke();
        }

        private void ApplyScreens()
        {
            if (_screenOff) _screenOff.SetActive(!IsOn);
            if (_screenBooting) _screenBooting.SetActive(IsOn && !IsReady);
            if (_screenReady) _screenReady.SetActive(IsReady);
        }

        private void PlaySound(AudioClip clip)
        {
            if (clip && _audioSystem != null)
                _audioSystem.PlayOneShot(clip, transform.position);
        }
    }
}
