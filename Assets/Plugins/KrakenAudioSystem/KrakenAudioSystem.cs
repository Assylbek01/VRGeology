using System.Collections.Generic;
using UnityEngine;

namespace Kraken.AudioSystem
{
    public class KrakenAudioSystem
    {
        public KrakenAudioSystem(int audioSourceCount)
        {
            audioSourcesParent = new GameObject("KrakenAudioSources").transform;

            for (int i = 0; i < audioSourceCount; i++)
            {
                CreateAudioSource();
            }
        }

        private List<KrakenAudioSource> audioSources = new List<KrakenAudioSource>();

        private Transform audioSourcesParent;

        public KrakenAudioSource GetAudioSource()
        {
            KrakenAudioSource source = null;
            for (int i = 0; i < audioSources.Count; i++)
            {
                if (!audioSources[i].GO.activeInHierarchy)
                {
                    source = audioSources[i];
                    break;
                }
            }

            if (source == null)
                source = CreateAudioSource();

            return source;
        }

        private KrakenAudioSource CreateAudioSource()
        {
            var newGO = new GameObject();
            newGO.transform.SetParent(audioSourcesParent);
            newGO.name = $"AudioSource_{audioSources.Count}";

            var audioSource = newGO.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.volume = 1.0f;
            audioSource.pitch = 1.0f;
            audioSource.spatialBlend = 1f;

            var krakenAudioSource = new KrakenAudioSource(audioSource, newGO, newGO.transform);
            audioSources.Add(krakenAudioSource);

            newGO.SetActive(false);
            return krakenAudioSource;
        }

        public KrakenAudioSource Play(AudioClip clip, Transform tr, bool loop = false, float volume = 1f)
        {
            var source = PrepareAudioSource(clip, tr, loop, volume);

            source.Play();

            return source;
        }

        public KrakenAudioSource Play(AudioClip clip, bool loop = false, float volume = 1f)
        {
            var source = PrepareAudioSource(clip, loop, volume);

            source.Play();

            return source;
        }

        public KrakenAudioSource PlayDelayed(AudioClip clip, Transform tr, float delay = 0, bool loop = false, float volume = 1f)
        {
            var source = PrepareAudioSource(clip, tr, loop, volume);
            source.PlayDelayed(delay);

            return source;
        }

        private KrakenAudioSource PrepareAudioSource(AudioClip clip, Transform tr, bool loop = false, float volume = 1f)
        {
            var source = GetAudioSource();

            source.Tr.SetParent(tr);
            source.Tr.localPosition = Vector3.zero;

            source.Clip = clip;
            source.Volume = volume;
            source.Loop = loop;

            return source;
        }

        private KrakenAudioSource PrepareAudioSource(AudioClip clip, bool loop = false, float volume = 1f)
        {
            var source = GetAudioSource();
            source.SpatialBlend = 0;
            source.Clip = clip;
            source.Volume = volume;
            source.Loop = loop;

            return source;
        }

        public KrakenAudioSource PlayOneShot(AudioClip clip, Vector3 position, float volumeScale = 1f)
        {
            var source = GetAudioSource();
            source.Tr.position = position;
            source.PlayOneShot(clip, volumeScale);

            return source;
        }

        public KrakenAudioSource PlayOneShot(AudioClip clip, Transform tr, float volumeScale = 1f)
        {
            var source = GetAudioSource();
            source.Tr.SetParent(tr);
            source.Tr.localPosition = Vector3.zero;
            source.PlayOneShot(clip, volumeScale);

            return source;
        }

        public KrakenAudioSource PlayOneShot(AudioClip clip, float volumeScale = 1f)
        {
            var source = GetAudioSource();
            source.SpatialBlend = 0;
            source.PlayOneShot(clip, volumeScale);

            return source;
        }
    }
}
