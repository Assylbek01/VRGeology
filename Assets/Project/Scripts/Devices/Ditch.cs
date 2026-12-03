using System;
using System.Collections.Generic;
using Kraken.AudioSystem;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

public class Ditch : MonoBehaviour
{
    [SerializeField] List<Transform> validTransforms;
    [SerializeField] private GameObject hitPS;
    [SerializeField] private Rigidbody debris;
    [SerializeField] private AudioClip hitSound;
    [Inject]
    private KrakenAudioSystem audioSystem;
    private float hitThreshold = 0.1f;
    private float secondHitRadius = 0.2f;
    private Vector3? lastHitPosition = null;

    private void OnCollisionEnter(Collision collision)
    {
        float impulse = collision.impulse.magnitude;
        if (impulse > hitThreshold && IsValid(collision.transform))
            Hit(collision, impulse);
    }

    public void Hit(Collision collision, float impulse)
    {
        ContactPoint contact = collision.contacts[0];
        Vector3 position = contact.point;
        Vector3 normal = -contact.normal;

        Quaternion rotation = Quaternion.LookRotation(normal);

        Instantiate(hitPS, position, rotation);
        PlaySound(position, impulse);

        if (lastHitPosition != null && enabled)
        {
            float distance = ((Vector3)lastHitPosition - position).magnitude;
            if (distance < secondHitRadius)
            {
                Rigidbody piece = SpawnSample(position);
                piece.AddForce(collision.contacts[0].normal * 0.5f, ForceMode.VelocityChange);

                lastHitPosition = null;
            }

        }
        lastHitPosition = position;
    }

    public Rigidbody Hit(Vector3 position, float impulse)
    {
        Instantiate(hitPS, position, Quaternion.identity);
        PlaySound(position, impulse);

        if (lastHitPosition != null && enabled)
        {
            float distance = ((Vector3)lastHitPosition - position).magnitude;
            if (distance < secondHitRadius)
            {
                lastHitPosition = null;
                return SpawnSample(position);
            }

        }
        lastHitPosition = position;
        return null;
    }

    private Rigidbody SpawnSample(Vector3 position)
    {
        Quaternion randomRotation = Random.rotation;

        float randomScale = Random.Range(0.4f, 0.6f);

        Rigidbody piece = Instantiate(debris, position, randomRotation);
        piece.transform.localScale *= randomScale;

        return piece;
    }

    private bool IsValid(Transform tr)
    {
        return validTransforms.Contains(tr);
    }

    private void PlaySound(Vector3 position, float impulse)
    {
        float pitch = Random.Range(1.0f, 1.07f);
        float volume = Mathf.Clamp(0.3f + impulse, 0.4f, 1);

        KrakenAudioSource source = audioSystem.PlayOneShot(hitSound, position, volume);
        source.Pitch = pitch;
    }

}
