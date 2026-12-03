using UnityEngine;

public class Sprayable : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Texture2D brushTexture;
    [SerializeField] private int brushSize = 4;
    [SerializeField] private int textureSize = 512;
    private RenderTexture grindTexture;
    private Material material;

    private void Start()
    {
        material = meshRenderer.material;
        grindTexture = new RenderTexture(textureSize, textureSize, 0);
        grindTexture.Create();
        material.SetTexture("_GrindedMask", grindTexture);
    }

    public void PaintAtUV(Vector2 uv)
    {
        RenderTexture activeRT = RenderTexture.active;
        RenderTexture.active = grindTexture;

        GL.PushMatrix();
        GL.LoadPixelMatrix(0, grindTexture.width, grindTexture.height, 0);

        float x = uv.x * grindTexture.width - brushSize / 2f;
        float y = (1f - uv.y) * grindTexture.height - brushSize / 2f;

        Graphics.DrawTexture(new Rect(x, y, brushSize, brushSize), brushTexture);

        GL.PopMatrix();
        RenderTexture.active = activeRT;
    }
}