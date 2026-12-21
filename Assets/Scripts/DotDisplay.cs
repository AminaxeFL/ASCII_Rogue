using UnityEngine;
using UnityEngine.UI;

public class DotDisplay : MonoBehaviour
{
    public int columns = 40;
    public int rows = 20;
    public int dotSize = 3;
    public int gap = 2;
    public Color dotColor = Color.white;
    public Color bgColor = Color.black;

    RawImage img;
    Texture2D tex;
    Color32[] buf;
    bool[] grid;
    int cell;
    bool needRedraw;

    public int Columns { get { return columns; } }
    public int Rows { get { return rows; } }

    void Start()
    {
        img = GetComponent<RawImage>();
        cell = dotSize + gap;
        if (cell < 1) cell = 1;

        grid = new bool[columns * rows];
        buf = new Color32[columns * cell * rows * cell];

        tex = new Texture2D(columns * cell, rows * cell, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        img.texture = tex;
        img.rectTransform.sizeDelta = new Vector2(tex.width, tex.height);

        needRedraw = true;
    }

    void LateUpdate()
    {
        if (!needRedraw) return;
        needRedraw = false;
        Redraw();
    }

    public void SetDot(int x, int y, bool on)
    {
        if (x < 0 || y < 0 || x >= columns || y >= rows) return;
        int i = y * columns + x;
        if (grid[i] == on) return;
        grid[i] = on;
        needRedraw = true;
    }

    public bool GetDot(int x, int y)
    {
        if (x < 0 || y < 0 || x >= columns || y >= rows) return false;
        return grid[y * columns + x];
    }

    public void Clear()
    {
        for (int i = 0; i < grid.Length; i++) grid[i] = false;
        needRedraw = true;
    }

    void Redraw()
    {
        int w = tex.width;
        int h = tex.height;

        for (int i = 0; i < buf.Length; i++) buf[i] = bgColor;

        for (int y = 0; y < rows; y++)
        {
            int src = (rows - 1 - y) * columns;
            int y0 = y * cell;

            for (int x = 0; x < columns; x++)
            {
                if (!grid[src + x]) continue;
                int x0 = x * cell;

                for (int py = 0; py < dotSize; py++)
                {
                    int row = (h - 1 - (y0 + py)) * w + x0;
                    for (int px = 0; px < dotSize; px++) buf[row + px] = dotColor;
                }
            }
        }

        tex.SetPixels32(buf);
        tex.Apply(false);
    }

    void OnDestroy()
    {
        if (tex == null) return;
        if (Application.isPlaying) Destroy(tex);
        else DestroyImmediate(tex);
    }
}
