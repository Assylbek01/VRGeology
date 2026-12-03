using System.Collections.Generic;
using DG.Tweening;
using Kraken.AudioSystem;
using UnityEngine;
using Zenject;

public class DrillPipeSea : DrillPipeBase
{
    [SerializeField] private List<Rigidbody> kerns;
    [SerializeField] private LineRenderer rope;
    [SerializeField] private AudioClip humSound;

    [Inject]
    private KrakenAudioSystem audioSystem;
    private float downDuration = 10f;
    private float delay = 1.5f;
    private float upDuration = 8f;

    private void Update()
    {
        rope.SetPosition(1, pipe.transform.position);
    }

    public override void Drill()
    {
        float downDistance = -pipe.localPosition.y;
        float upDistance = 0.5f;

        Sequence sequence = DOTween.Sequence();

        sequence.Append(
            pipe.transform.DOLocalMoveY(pipe.transform.localPosition.y + downDistance, downDuration)
                    .SetEase(Ease.InOutSine)
        );
        sequence.JoinCallback(LoweringEffects);

        sequence.AppendInterval(delay);
        sequence.JoinCallback(Loweredffects);

        sequence.Append(
            pipe.transform.DOLocalMoveY(pipe.transform.localPosition.y + upDistance, upDuration)
                    .SetEase(Ease.InOutSine)
        );
        sequence.JoinCallback(LiftingEffect);

        sequence.AppendCallback(EnableKerns);
    }

    private KrakenAudioSource humSource;

    private void LoweringEffects()
    {
        humSource = audioSystem.Play(humSound, transform, true, 1);
        humSource.Volume = 0f;
        DOTween.To(() => humSource.Volume, x => humSource.Volume = x, 1f, 2f);
        DOTween.To(() => humSource.Pitch, x => humSource.Pitch = x, 2f, 2f);
    }

    private void Loweredffects()
    {
        DOTween.To(() => humSource.Pitch, x => humSource.Pitch = x, 0f, 2f);
    }

    private void LiftingEffect()
    {
        humSource.Volume = 0f;
        humSource.Pitch = 1f;
        DOTween.To(() => humSource.Volume, x => humSource.Volume = x, 1f, 2f);
        DOTween.To(() => humSource.Pitch, x => humSource.Pitch = x, 2f, 2f);
    }

    protected override void EnableKerns()
    {
        base.EnableKerns();

        base.EnableKerns();
        foreach (Rigidbody kern in kerns)
        {
            kern.isKinematic = false;
        }
        DOTween.To(() => humSource.Pitch, x => humSource.Pitch = x, 0f, 2f).OnComplete(() => humSource.Stop());
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.name);
    }
}
