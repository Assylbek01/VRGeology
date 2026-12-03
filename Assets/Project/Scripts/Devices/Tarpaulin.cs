using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Kraken.AudioSystem;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Zenject;
using Random = UnityEngine.Random;

public class Tarpaulin : MonoBehaviour
{
    [SerializeField] private XRBaseInteractable grab;
    [SerializeField] private Rigidbody rgb;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform pourOutPoint;
    [SerializeField] private AudioClip tarpaulinSound;
    [SerializeField] private AudioClip pourSound;
    [SerializeField] private ParticleSystem pourPS;
    [SerializeField] private List<Takeable> takeables = new List<Takeable>();
    [SerializeField] private bool isClosed = true;

    [Inject]
    private KrakenAudioSystem audioSystem;
    private int sampleCount = 8;
    private bool onCooldown = false;
    private float cooldown = 0.2f;
    public event Action OnFilled;

    private void Update()
    {
        if (takeables.Count > 0 && rgb.linearVelocity.magnitude > 2f && grab.isSelected && !onCooldown)
        {
            PourOut();
            LaunchCooldown();
        }
    }

    private void PourOut()
    {
        int count = Mathf.Clamp(Random.Range(1, 5), 1, takeables.Count);
        for (int i = 0; i < count; i++)
        {
            Takeable takeable = takeables[0];
            takeable.transform.position = pourOutPoint.transform.position + Vector3.right * Random.Range(-0.05f, 0.05f);
            takeable.gameObject.SetActive(true);
            takeable.Rgb.AddForce(pourOutPoint.forward * 0.5f);
            takeables.Remove(takeable);
        }
        KrakenAudioSource source = audioSystem.PlayOneShot(pourSound, pourOutPoint);
        source.Pitch = Random.Range(1.0f, 1.07f);
        Instantiate(pourPS, pourOutPoint);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Takeable takeable) && !isClosed)
        {
            takeables.Add(takeable);

            if (takeables.Count == sampleCount)
            {
                Close();
                EnableGrab();
                OnFilled?.Invoke();
            }
        }
    }

    private void EnableGrab()
    {
        grab.enabled = true;
        foreach (Collider collider in grab.colliders)
            collider.enabled = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Takeable takeable))
        {
            takeables.Remove(takeable);
        }
    }


    public void Open()
    {
        if (!isClosed)
            return;

        Debug.Log("Open");
        isClosed = false;
        Clear();
        enabled = false;
        animator.SetTrigger("Open");
        audioSystem.PlayOneShot(tarpaulinSound, transform.position);
    }

    public void Close()
    {
        if (isClosed)
            return;

        Debug.Log("Close");
        isClosed = true;
        enabled = true;
        animator.SetTrigger("Close");
        audioSystem.PlayOneShot(tarpaulinSound, transform.position);

        if (takeables.Count > 0)
        {
            foreach (Takeable takeable in takeables)
            {
                takeable.gameObject.SetActive(false);
            }
        }
    }

    private void Clear()
    {
        foreach (Takeable takeable in takeables)
        {
            Destroy(takeable.gameObject);
        }
        takeables.Clear();
    }

    private async void LaunchCooldown()
    {
        onCooldown = false;
        await UniTask.Delay(TimeSpan.FromSeconds(cooldown));
        onCooldown = true;
    }

}
