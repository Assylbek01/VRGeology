using DG.Tweening;
using Kraken.AudioSystem;
using UnityEngine;
using Zenject;

public class DrillPipeLand : DrillPipeBase
{
    [SerializeField] private Rigidbody[] kerns;
    [SerializeField] private ParticleSystem waterPS;
    [SerializeField] private AudioClip humSound;
    [SerializeField] private AudioClip dirllingSound;
    [SerializeField] private LineRenderer rope;
    [SerializeField] private Transform pipePivot;

    [Inject]
    private KrakenAudioSystem audioSystem;

    private float downDuration = 10f;
    private float delay = 1.5f;
    private float upDuration = 5f;

    private void Start()
    {
        rope.SetPosition(0, rope.transform.position);
    }

    private void Update()
    {
        rope.SetPosition(1, pipePivot.position);
    }

    public override void Drill()
    {
        float rotationSpeed = 450f;
        float downDistance = -pipe.localPosition.y;
        float upDistance = 0.6f;

        float totalRotation = rotationSpeed * downDuration;

        Sequence sequence = DOTween.Sequence();

        sequence.Append(
            pipe.transform.DORotate(new Vector3(0, totalRotation, 0), downDuration, RotateMode.FastBeyond360)
                    .SetEase(Ease.Linear)
        );
        sequence.Join(
            pipe.transform.DOLocalMoveY(pipe.transform.localPosition.y + downDistance, downDuration)
                    .SetEase(Ease.InOutSine)
        );
        sequence.JoinCallback(ActivateEffects);

        sequence.AppendInterval(delay);
        sequence.Join(
            pipe.transform.DORotate(new Vector3(0, rotationSpeed, 0), delay, RotateMode.FastBeyond360)
                    .SetEase(Ease.Linear)
        );
        sequence.JoinCallback(DeactivateEffects);

        sequence.Append(
            pipe.transform.DOLocalMoveY(pipe.transform.localPosition.y + upDistance, upDuration)
                    .SetEase(Ease.InOutSine)
        ).OnComplete(EnableKerns);
    }

    private KrakenAudioSource drillSource;
    private KrakenAudioSource humSource;

    private void ActivateEffects()
    {
        waterPS.Play();

        drillSource = audioSystem.Play(dirllingSound, transform, false, 0f);
        DOTween.To(() => drillSource.Volume, x => drillSource.Volume = x, 1f, 3f);

        humSource = audioSystem.Play(humSound, transform, true, 1);
        humSource.Volume = 0f;
        DOTween.To(() => humSource.Volume, x => humSource.Volume = x, 1f, 2f);
        DOTween.To(() => humSource.Pitch, x => humSource.Pitch = x, 2f, 2f);
    }

    private void DeactivateEffects()
    {
        waterPS.Stop();

        DOTween.To(() => drillSource.Pitch, x => drillSource.Pitch = x, 0.8f, 0.8f);
        DOTween.To(() => drillSource.Volume, x => drillSource.Volume = x, 0f, 0.8f).OnComplete(() => drillSource.Stop());
        DOTween.To(() => humSource.Pitch, x => humSource.Pitch = x, 0f, 2f).OnComplete(() => humSource.Stop());
    }

    protected override void EnableKerns()
    {
        base.EnableKerns();
        foreach (Rigidbody kern in kerns)
        {
            kern.isKinematic = false;
        }
        kerns[kerns.Length - 1].isKinematic = true;
    }

}
