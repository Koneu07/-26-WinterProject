using UnityEngine;

public class Tile : MonoBehaviour
{
    public int x;
    public int z;
    public Unit currentUnit;

    private Renderer tileRenderer;
    private Color baseColor;

    public void Init(int x, int z, Color color)
    {
        this.x = x;
        this.z = z;
        tileRenderer = GetComponent<Renderer>();
        baseColor = color;
        tileRenderer.material.color = baseColor;
    }

    public void SetHighlightColor(Color color)
    {
        tileRenderer.material.color = color;
    }

    public void ResetColor()
    {
        tileRenderer.material.color = baseColor;
    }
}