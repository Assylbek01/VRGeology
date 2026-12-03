using System;
using Kraken.AudioSystem;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

public class Stone : MonoBehaviour
{
    [SerializeField] private float hitThreshold = 0.5f;
    [SerializeField] private int hitsToBreak = 3;
    [SerializeField] private GameObject hitPS;
    [SerializeField] private GameObject brokenPS;
    [SerializeField] private GameObject debris;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip brokenSound;
    [SerializeField] private GameObject[] inbuiltDebris;
    [SerializeField] private int debrisCount = 3;
    [SerializeField] private bool hide = false;
    [Inject]
    private KrakenAudioSystem audioSystem;
    private bool isBroken = false;
    public event Action OnBroken;

    void OnCollisionEnter(Collision collision)
    {
        float impulse = collision.impulse.magnitude;
        if (impulse > hitThreshold && collision.transform.TryGetComponent(out Hammer hammer))
            Hit(collision);
    }

    private void Hit(Collision collision)
    {
        ContactPoint contact = collision.contacts[0];
        Vector3 position = contact.point;
        Vector3 normal = -contact.normal;

        Quaternion rotation = Quaternion.LookRotation(normal);

        Instantiate(hitPS, position, rotation);

        if (isBroken || !enabled)
            return;

        hitsToBreak--;
        if (hitsToBreak == 0)
        {
            Break();
            audioSystem.PlayOneShot(brokenSound, position);
        }
        else
            audioSystem.PlayOneShot(hitSound, position);
    }

    private void Break()
    {
        isBroken = true;
        OnBroken?.Invoke();

        Instantiate(brokenPS, transform.position, Quaternion.identity);

        for (int i = 0; i < debrisCount; i++)
        {
            // Случайная ротация
            Quaternion randomRotation = Random.rotation;

            // Случайный масштаб (например, от 0.8 до 1.2)
            float randomScale = Random.Range(0.8f, 1.2f);

            GameObject piece;
            if (i < inbuiltDebris.Length)
            {
                piece = inbuiltDebris[i];
                piece.transform.position = transform.position + Vector3.up * 0.1f;
                piece.transform.rotation = randomRotation;
                piece.transform.SetParent(null);
                piece.gameObject.SetActive(true);
            }
            else
                piece = Instantiate(debris, transform.position + Vector3.up * 0.1f, randomRotation);

            // Применяем масштаб
            piece.transform.localScale *= randomScale;
        }

        if (hide)
            gameObject.SetActive(false);
    }
}
