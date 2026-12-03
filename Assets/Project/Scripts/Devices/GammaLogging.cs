using System;
using DG.Tweening;
using UnityEngine;

public class GammaLogging : MonoBehaviour
{
    [SerializeField] private float depth = 13;
    [SerializeField] private float duration = 5;
    [SerializeField] private ParticleSystem longitudinalWavesPS;
    [SerializeField] private ParticleSystem transverseWavesPS;
    [SerializeField] private ParticleSystem lambWavesPS;
    public event Action OnReadyToShine;
    public void Launch()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(transform.DOMoveY(-depth, duration).SetRelative().SetEase(Ease.Linear));

        sequence.AppendInterval(1f).OnComplete(() => OnReadyToShine?.Invoke());
    }

    public void LongitudinalWaves()
    {
        longitudinalWavesPS.Play();
        transverseWavesPS.Stop();
        lambWavesPS.Stop();
    }

    public void TransverseWaves()
    {
        longitudinalWavesPS.Stop();
        transverseWavesPS.Play();
        lambWavesPS.Stop();
    }

    public void LambWaves()
    {
        longitudinalWavesPS.Stop();
        transverseWavesPS.Stop();
        lambWavesPS.Play();
    }

    public void StopWaves()
    {
        longitudinalWavesPS.Stop();
        transverseWavesPS.Stop();
        lambWavesPS.Stop();
    }
}