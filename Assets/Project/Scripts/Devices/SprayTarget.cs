using System;
using UnityEngine;

public class SprayTarget : MonoBehaviour
{
    [SerializeField] private Spray spray;
    [SerializeField] private float sprayDuration;
    [SerializeField] private float sprayTime;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Material sprayedMaterial;
    private bool inZone = false;
    private bool isSprayed = false;
    public event Action OnSprayed;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!meshRenderer)
            meshRenderer = GetComponent<MeshRenderer>();
    }
#endif

    private void Update()
    {
        if (sprayTime > sprayDuration && !isSprayed)
        {
            Sprayed();
            OnSprayed?.Invoke();
            return;
        }

        if (inZone && spray.IsSpraying)
        {
            sprayTime += Time.deltaTime;
        }
    }

    private void Sprayed()
    {
        meshRenderer.material = sprayedMaterial;
        isSprayed = true;
        enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform == spray.transform)
            inZone = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform == spray.transform)
            inZone = false;
    }
}
