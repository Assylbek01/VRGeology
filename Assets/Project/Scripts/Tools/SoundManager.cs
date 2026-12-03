using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Kraken.AudioSystem;
using UnityEngine;
using Zenject;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioPreset[] audioPresets;
    private List<KrakenAudioSource> sources = new List<KrakenAudioSource>();


    [Inject]
    private KrakenAudioSystem krakenAudioSystem;

    private void Start()
    {
        foreach (var preset in audioPresets)
        {
            var source = PlayPreset(preset);
            sources.Add(source);
        }
    }

    void OnEnable()
    {
        for (int i = 0; i < sources.Count; i++)
        {
            if (sources[i] != null && !sources[i].IsPlaying && sources[i].Clip == audioPresets[i].clip)
                sources[i].Play();
            else
                sources[i] = PlayPreset(audioPresets[i]);
        }
    }

    private KrakenAudioSource PlayPreset(AudioPreset preset)
    {
        KrakenAudioSource source = null;
        switch (preset.type)
        {
            case AudioPreset.AudioType.OneShot:
                source = krakenAudioSystem.PlayOneShot(preset.clip, preset.volume);
                break;
            case AudioPreset.AudioType.Loop:
                source = krakenAudioSystem.Play(preset.clip, true, preset.volume);
                break;
        }

        return source;
    }

    void OnDisable()
    {
        for (int i = 0; i < sources.Count; i++)
        {
            if (sources[i] != null && sources[i].IsPlaying && sources[i].Clip == audioPresets[i].clip)
            {
                sources[i].Stop();
            }
        }
    }

    [Serializable]
    private class AudioPreset
    {
        [field: SerializeField] public AudioClip clip { get; private set; }
        [field: SerializeField] public float volume { get; private set; } = 1;
        [field: SerializeField] public AudioType type { get; private set; }


        public enum AudioType
        {
            OneShot,
            Loop
        }

    }
}
