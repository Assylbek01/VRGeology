using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

namespace Kraken.AudioSystem
{
	public class KrakenAudioSource
	{
		public KrakenAudioSource(AudioSource source, GameObject go, Transform tr)
		{
			AudioSource = source;
			GO = go;
			Tr = tr;
			_initialParent = tr.parent;
		}

		public AudioSource AudioSource { get; private set; }
		public GameObject GO { get; private set; }
		public Transform Tr { get; private set; }
		private Transform _initialParent;

		public bool IsPlaying => AudioSource.isPlaying;
		public AudioClip Clip { get { return AudioSource.clip; } set { AudioSource.clip = value; } }
		public float Volume { get { return AudioSource.volume; } set { AudioSource.volume = value; } }
		public float SpatialBlend { get { return AudioSource.spatialBlend; } set { AudioSource.spatialBlend = value; } }
		public float Pitch { get { return AudioSource.pitch; } set { AudioSource.pitch = value; } }
		public bool Loop
		{
			get { return AudioSource.loop; }
			set
			{
				AudioSource.loop = value;

				if (!value)
					StartDisablingRoutine(AudioSource.clip.length - AudioSource.time);
			}
		}

		public void PlayOneShot(AudioClip clip, float volumeScale = 1f)
		{
			GO.SetActive(true);
			StopDisablingRoutine();
			AudioSource.PlayOneShot(clip, volumeScale);
			StartDisablingRoutine(clip.length);
		}

		public void Play()
		{
			GO.SetActive(true);
			StopDisablingRoutine();
			AudioSource.Play();
			StartDisablingRoutine(AudioSource.clip.length);
		}

		public void PlayDelayed(float delay)
		{
			GO.SetActive(true);
			StopDisablingRoutine();
			AudioSource.PlayDelayed(delay);
			StartDisablingRoutine(AudioSource.clip.length + delay);
		}

		public void Stop()
		{
			AudioSource.Stop();
			ReturnToPool();
		}

		private void StopDisablingRoutine()
		{
			if (cancellationToken != null)
			{
				cancellationToken.Cancel();
			}
		}

		private void StartDisablingRoutine(float delay)
		{
			cancellationToken = new CancellationTokenSource();
			DisableAfterDelay(delay, cancellationToken);
		}

		private CancellationTokenSource cancellationToken;
		private async UniTask DisableAfterDelay(float delay, CancellationTokenSource cancelTokenSource)
		{
			// Adding 0.5f to let audioSource to end its clip
			await UniTask.WaitForSeconds(delay + 0.5f, cancellationToken: cancelTokenSource.Token);

			if (!AudioSource.isPlaying)
				ReturnToPool();
		}

		private void ReturnToPool()
		{
			Volume = 1f;
			Pitch = 1f;
			GO.SetActive(false);
			Tr.SetParent(_initialParent);
		}
	}
}
