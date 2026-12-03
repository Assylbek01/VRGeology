using System;
using UnityEngine;

public class Scrubbable : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRenderer;
    [field: SerializeField] public ParticleSystem ScrubbingPS { get; private set; }
    [field: SerializeField] public MeshCollider PaintCollider { get; private set; }
    [SerializeField] private MeshCollider ownCollider;
    [SerializeField] private Texture2D brushTexture;
    [SerializeField] private int brushSize = 10;
    [SerializeField] private int textureSize = 256;
    private Material material;
    private RenderTexture grindTexture;
    private float percent;
    public Action<float> OnScrubbed;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!meshRenderer)
            meshRenderer = GetComponent<MeshRenderer>();

        if (!ownCollider)
            ownCollider = GetComponent<MeshCollider>();
    }
#endif

    private void Awake()
    {
        material = meshRenderer.material;
        grindTexture = new RenderTexture(textureSize, textureSize, 0);
        grindTexture.Create();
        material.SetTexture("_GrindedMask", grindTexture);

        if (!PaintCollider)
        {
            GameObject paintObj = new GameObject("PaintCollider");
            paintObj.transform.SetParent(transform);
            paintObj.transform.localPosition = Vector3.zero;
            paintObj.transform.localRotation = Quaternion.identity;

            Rigidbody rb = paintObj.AddComponent<Rigidbody>();
            rb.isKinematic = true;

            PaintCollider = paintObj.AddComponent<MeshCollider>();
            PaintCollider.sharedMesh = ownCollider.sharedMesh;
            PaintCollider.convex = false;
        }

        Physics.IgnoreCollision(ownCollider, PaintCollider, true);
    }

    public void PaintAtUV(Vector2 uv)
    {
        Debug.Log($"Painting at UV: {uv}");
        RenderTexture activeRT = RenderTexture.active;
        RenderTexture.active = grindTexture;

        GL.PushMatrix();
        GL.LoadPixelMatrix(0, grindTexture.width, grindTexture.height, 0);

        float x = uv.x * grindTexture.width - brushSize / 2f;
        float y = (1f - uv.y) * grindTexture.height - brushSize / 2f;

        Graphics.DrawTexture(new Rect(x, y, brushSize, brushSize), brushTexture);

        GL.PopMatrix();
        RenderTexture.active = activeRT;

        CalculateFillPercentage();
    }

    private void CalculateFillPercentage()
    {
        // 1. Копируем RenderTexture в Texture2D
        Texture2D tempTex = new Texture2D(grindTexture.width, grindTexture.height, TextureFormat.R8, false, true);
        RenderTexture active = RenderTexture.active;
        RenderTexture.active = grindTexture;

        tempTex.ReadPixels(new Rect(0, 0, grindTexture.width, grindTexture.height), 0, 0);
        tempTex.Apply();

        RenderTexture.active = active;

        // 2. Получаем все пиксели
        Color[] pixels = tempTex.GetPixels();
        int filled = 0;

        // 3. Подсчёт "зачищенных" пикселей (например, яркость > 0.5)
        foreach (var px in pixels)
        {
            if (px.r > 0.5f) filled++;
        }

        percent = (float)filled / pixels.Length;

        OnScrubbed?.Invoke(percent);
    }
}
