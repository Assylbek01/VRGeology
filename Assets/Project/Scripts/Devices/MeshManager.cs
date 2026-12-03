#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class MeshManager : MonoBehaviour
{
    [SerializeField] private Vector3[] normalCopy;
    [SerializeField] private bool debug;

    [ContextMenu("Copy Normals")]
    public void Inspector_CopyUVs()
    {
        var meshFilter = GetComponent<MeshFilter>();
        if (meshFilter != null)
            normalCopy = meshFilter.sharedMesh.normals;
        else
            Debug.LogError("MeshFilter == null");
    }

    [ContextMenu("Paste Normals")]
    public void Inspector_PasteUVs()
    {
        var meshFilter = GetComponent<MeshFilter>();

        if (meshFilter != null && normalCopy != null && normalCopy.Length != 0)
        {
            meshFilter.sharedMesh.normals = normalCopy;
            EditorUtility.SetDirty(gameObject);
        }
        else if (meshFilter == null)
            Debug.LogError("MeshFilter == null");
        else if (normalCopy == null)
            Debug.LogError("uvNormals == null");
        else if (normalCopy.Length == 0)
            Debug.LogError("uvNormals.Length == 0");
    }

    [ContextMenu("Save model")]
    public void Inspector_SaveModel()
    {
        var meshFilter = GetComponent<MeshFilter>();
        SaveMesh(meshFilter.sharedMesh);
    }

    [ContextMenu("ResetScale")]
    public void ResetScale()
    {
        var meshFilter = GetComponent<MeshFilter>();
        Mesh meshCopy = Object.Instantiate(meshFilter.sharedMesh);

        Vector3 scale = transform.localScale;
        Vector3[] vertices = meshCopy.vertices;

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 vertex = vertices[i];
            vertex.x *= scale.x;
            vertex.y *= scale.y;
            vertex.z *= scale.z;

            vertices[i] = vertex;
        }
        meshCopy.vertices = vertices;
        meshCopy.RecalculateBounds();
        meshFilter.sharedMesh = meshCopy;

        transform.localScale = Vector3.one;
    }

    [ContextMenu("Normalize model")]
    private void CenterPivotToMesh()
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null)
        {
            Debug.LogError("No MeshFilter or sharedMesh found!");
            return;
        }

        // Записываем объект меша и трансформ для возможности отката через Undo
        Undo.RecordObject(mf.sharedMesh, "Center Pivot to Mesh");
        Undo.RecordObject(transform, "Center Pivot to Mesh");

        // Получаем текущий меш
        Mesh mesh = Instantiate(mf.sharedMesh);

        // Вычисляем центр меша в локальных координатах
        Vector3 center = transform.position + mf.sharedMesh.bounds.center;

        Vector3 shift = center - transform.position;
        Vector3[] vertices = mesh.vertices;
        for (int i = 0; i < vertices.Length; i++)
        {
            vertices[i] -= shift;
        }

        // Обновляем вершины меша
        mesh.vertices = vertices;
        mesh.RecalculateBounds();

        // Перемещаем объект в новый центр
        transform.position = center;
        mf.mesh = mesh;
    }

    // [ContextMenu("Save Convex")]
    // private void SaveMeshColliderModel()
    // {
    //     var meshFilter = GetComponent<MeshFilter>();
    //     var originMesh = meshFilter.sharedMesh;
    //     var calc = new ConvexHullCalculator();
    //     List<Vector3> verts = new List<Vector3>();
    //     List<int> tris = originMesh.triangles.ToList();
    //     List<Vector3> normals = originMesh.normals.ToList();
    //     List<Vector3> points = originMesh.vertices.ToList();

    //     calc.GenerateHull(points, true, ref verts, ref tris, ref normals);

    //     var mesh = new Mesh();
    //     mesh.SetVertices(verts);
    //     mesh.SetTriangles(tris, 0);
    //     mesh.SetNormals(normals);

    //     mesh.RecalculateBounds();
    //     mesh.RecalculateNormals();

    //     SaveMesh(mesh);
    // }

    private void OnDrawGizmos()
    {
        if (!debug)
            return;
        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null)
        {
            Debug.LogError("No MeshFilter or sharedMesh found!");
            return;
        }
        Gizmos.DrawSphere(transform.position + mf.sharedMesh.bounds.center, 1);
    }

    private void SaveMesh(Mesh mesh)
    {
        string savePath = "Assets/";
        if (PlayerPrefs.HasKey("MeshManagerSavePath"))
            savePath = PlayerPrefs.GetString("MeshManagerSavePath");
        savePath = EditorUtility.SaveFolderPanel("Save Fragments To Asset", savePath, "");
        if (string.IsNullOrEmpty(savePath)) return; // Folder selection was canceled
        savePath = FileUtil.GetProjectRelativePath(savePath) + "/";
        if (string.IsNullOrEmpty(savePath)) return;

        PlayerPrefs.SetString("MeshManagerSavePath", savePath);
        string fileNameWithoutExtension = savePath + gameObject.name;
        string postfix = "";
        string postfixExt = "";
        string fileExtension = ".asset";

        Mesh meshToSave = Object.Instantiate(mesh);
        meshToSave.uv2 = null;
        meshToSave.uv3 = null;
        meshToSave.uv4 = null;
        meshToSave.uv5 = null;
        meshToSave.uv6 = null;
        meshToSave.uv7 = null;
        meshToSave.uv8 = null;
        meshToSave.colors = null;

        // Устанавливаем Read/Write доступ
        meshToSave.MarkDynamic(); // Позволяет изменять меш после загрузки

        int i = 0;
        while (File.Exists(fileNameWithoutExtension + postfix + postfixExt + fileExtension))
            postfixExt = (i++ == 0 ? "" : "_" + i);

        string absoluteFileName = fileNameWithoutExtension + postfix + postfixExt + fileExtension;

        AssetDatabase.CreateAsset(meshToSave, absoluteFileName);
        AssetDatabase.SaveAssets();
    }


    [ContextMenu("Merge materials")]
    private void CombineMaterials()
    {
        var meshFilter = GetComponent<MeshFilter>();

        if (meshFilter == null)
        {
            Debug.LogWarning("Нет MeshFilter на объекте.");
            return;
        }

        // Делаем копию меша, чтобы не трогать оригинал
        Mesh meshCopy = Instantiate(meshFilter.sharedMesh);

        // Объединяем все сабмеши в один
        if (meshCopy.subMeshCount > 1)
        {
            meshCopy.subMeshCount = 1;
            int[] allTriangles = meshFilter.sharedMesh.triangles;
            meshCopy.SetTriangles(allTriangles, 0);
        }

        meshCopy.RecalculateBounds();
        meshCopy.RecalculateNormals();

        meshFilter.sharedMesh = meshCopy;
    }

}
#endif