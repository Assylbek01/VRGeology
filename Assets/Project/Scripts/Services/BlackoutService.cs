using Cysharp.Threading.Tasks;
using Kraken;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace BigDreamLab
{
    public class BlackoutService : MonoBehaviour
    {
        [SerializeField] private Volume volume;

        public async UniTask MoveWeight(float targetWeight, float duration)
        {
            var time = 0f;
            var initialWeight = volume.weight;

            while (time < duration)
            {
                var value = Mathf.InverseLerp(0, duration, time);
                volume.weight = Mathf.Lerp(initialWeight, targetWeight, value);
                time += Time.deltaTime;
                await UniTask.NextFrame();
            }

            volume.weight = targetWeight;
        }

        public void Initialize()
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}