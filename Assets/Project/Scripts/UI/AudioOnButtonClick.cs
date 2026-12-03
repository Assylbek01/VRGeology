using Kraken.AudioSystem;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace BigDreamLab
{
    public class AudioOnButtonClick : MonoBehaviour
    {
        [Inject]
        private KrakenAudioSystem _audioSystem;
        
        [SerializeField] private Button _button;
        [SerializeField] private AudioClip _clip;

        private void Start() => _button.onClick.AddListener(OnClick);
        private void OnDestroy() => _button.onClick.RemoveListener(OnClick);
        private void OnClick() => _audioSystem.PlayOneShot(_clip, transform.position);

        private void OnValidate()
        {
            if(!_button) _button = GetComponent<Button>();
        }
    }
}