using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BLINDED_AM_ME.Extensions;

public class AutoSlicer : MonoBehaviour
{
    [SerializeField] private GameObject[] objects;
    [SerializeField] Material capMaterial;

    [ContextMenu("Cut object")]
    private void Cut()
    {
        foreach (GameObject obj in objects)
        {
            var leftSide = obj;
            var leftMeshFilter = leftSide.GetComponent<MeshFilter>();
            var leftMeshRenderer = leftSide.GetComponent<MeshRenderer>();

            var materials = new List<Material>();
            leftMeshRenderer.GetSharedMaterials(materials);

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
                leftSide.transform.InverseTransformDirection(transform.forward),
                leftSide.transform.InverseTransformPoint(transform.position));

            var mesh = leftMeshFilter.sharedMesh;
            //var mesh = leftMeshFilter.mesh;

            // Cut
            var pieces = mesh.Cut(blade, capSubmeshIndex);

            leftSide.name = "LeftSide";
            leftMeshFilter.mesh = pieces.Item1;
            leftMeshRenderer.sharedMaterials = materials.ToArray();
            //leftMeshRenderer.materials = materials.ToArray();

            var rightSide = new GameObject("RightSide");
            var rightMeshFilter = rightSide.AddComponent<MeshFilter>();
            var rightMeshRenderer = rightSide.AddComponent<MeshRenderer>();

            rightSide.transform.SetPositionAndRotation(leftSide.transform.position, leftSide.transform.rotation);
            rightSide.transform.localScale = leftSide.transform.localScale;

            rightMeshFilter.mesh = pieces.Item2;
            rightMeshRenderer.sharedMaterials = materials.ToArray();
            //rightMeshRenderer.materials = materials.ToArray();
        }
    }

    private void OnDrawGizmos()
    {
        Quaternion rotation = Quaternion.LookRotation(transform.forward);
        Matrix4x4 trs = Matrix4x4.TRS(transform.position, rotation, transform.localScale);
        Gizmos.matrix = trs;
        Color32 color = Color.blue;
        color.a = 125;
        Gizmos.color = color;
        Gizmos.DrawCube(Vector3.zero, new Vector3(transform.localScale.x, transform.localScale.x, 0.0001f));
        Gizmos.matrix = Matrix4x4.identity;
        Gizmos.color = Color.white;
    }
    
}
