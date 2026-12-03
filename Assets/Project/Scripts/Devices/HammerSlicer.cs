using System;
using System.Collections.Generic;
using BLINDED_AM_ME.Extensions;
using UnityEngine;

public class HammerSlicer : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Transform blade;
    [SerializeField] private Material capMaterial;
    [SerializeField] private GameObject hitPS;
    [SerializeField] private float hitThreshold = 0.5f;
    [SerializeField] private float angleThreshold = 20f;
    private bool isSliced = false;
    public event Action OnSliced;

    private void OnCollisionEnter(Collision collision)
    {
        float impulse = collision.impulse.magnitude;

        // Проверяем, что удар достаточно сильный
        if (impulse > hitThreshold)
        {
            if (collision.contacts.Length > 0)
            {
                Vector3 hitDirection = collision.impulse.normalized;

                Vector3 surfaceNormal = collision.contacts[0].normal;

                float dotProduct = Vector3.Dot(hitDirection, surfaceNormal);

                if (Mathf.Abs(dotProduct) < angleThreshold)
                    Hit(collision);
                else
                    Debug.Log($"Удар не под прямым углом. Скалярное произведение: {dotProduct}");
            }
        }
    }

    private void Hit(Collision collision)
    {
        ContactPoint contact = collision.contacts[0];
        Vector3 position = contact.point;
        Vector3 normal = -contact.normal;

        Quaternion rotation = Quaternion.LookRotation(normal);

        Instantiate(hitPS, position, rotation);

        Cut(blade);
    }

    public void Cut(Transform bladeTransform)
    {
        if (!enabled || isSliced)
            return;

        var meshR = target.GetComponent<MeshRenderer>();
        var meshF = target.GetComponent<MeshFilter>();
        var meshC = target.GetComponent<MeshCollider>();

        var materials = new List<Material>();
        meshR.GetMaterials(materials);

        int capSubmeshIndex;
        if (materials.Contains(capMaterial))
            capSubmeshIndex = materials.IndexOf(capMaterial);
        else
        {
            capSubmeshIndex = materials.Count;
            materials.Add(capMaterial);
        }

        // set the blade relative to victim
        var blade = new Plane(
            transform.InverseTransformDirection(bladeTransform.up),
            transform.InverseTransformPoint(bladeTransform.position));

        var mesh = meshF.mesh;

        // Cut
        var pieces = mesh.Cut(blade, capSubmeshIndex);

        // Check if the original mesh still has vertices
        if (pieces.Item1.vertices.Length > 0)
        {
            meshF.mesh = pieces.Item1;
            meshR.materials = materials.ToArray();
            meshC.sharedMesh = pieces.Item1;
        }
        else
        {
            // If the original piece is empty, destroy the GameObject
            Destroy(gameObject);
            return;
        }

        // Check if the cut piece has vertices
        if (pieces.Item2.vertices.Length > 0)
        {
            var cuttedPart = new GameObject("CuttedPart");
            var cuttedMeshF = cuttedPart.AddComponent<MeshFilter>();
            var cuttedMeshR = cuttedPart.AddComponent<MeshRenderer>();
            var cuttedMeshC = cuttedPart.AddComponent<MeshCollider>();
            cuttedMeshC.convex = true;
            cuttedPart.AddComponent<Rigidbody>();

            cuttedPart.transform.SetPositionAndRotation(transform.position, transform.rotation);
            cuttedPart.transform.localScale = transform.localScale;

            cuttedMeshF.mesh = pieces.Item2;
            cuttedMeshR.materials = materials.ToArray();
            cuttedMeshC.sharedMesh = pieces.Item2;
        }

        if (!isSliced)
        {
            isSliced = true;
            OnSliced?.Invoke();
        }
    }

}