using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;

public class World : MonoBehaviour
{
    [SerializeField] string startText = "ASCII ROGUE";
    [SerializeField] int dotSize = 2;
    [SerializeField] int dotGap = 1;
    [SerializeField] float fireSpeed = 20f;
    [SerializeField] int fireHeat = 255;
    [SerializeField] int fireCooling = 12;
    [SerializeField] int fireSpread = 1;
    [SerializeField] int fireWind = 0;
    [SerializeField] Color logoColor = Color.white;
    [SerializeField] Color gridColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    [SerializeField] Color bgColor = Color.black;
    [SerializeField] float introHold = 3f;
    [SerializeField] float introFade = 3f;

    const int GlyphWidth = 5;
    const int GlyphHeight = 7;
    const int Advance = 6;
    const int RowStride = 6;

    static readonly string[] Font =
    {
        "A ..#../.#.#./#...#/#####/#...#/#...#/##.##",
        "B ####./#...#/#...#/####./#...#/#...#/####.",
        "C .####/#..../#..../#..../#..../#..../.####",
        "D ####./#...#/#...#/#...#/#...#/#...#/####.",
        "E #####/#..../#..../####./#..../#..../#####",
        "F #####/#..../#..../####./#..../#..../#....",
        "G .####/#..../#..../#.###/#...#/#...#/.####",
        "H #...#/#...#/#...#/#####/#...#/#...#/##.##",
        "I #####/..#../..#../..#../..#../..#../#####",
        "J ..###/...#./...#./...#./...#./#..#./.##..",
        "K #...#/#..#./#.#../##.../#.#../#..#./##.##",
        "L #..../#..../#..../#..../#..../#..../#####",
        "M #...#/##.##/#.#.#/#...#/#...#/#...#/#...#",
        "N #...#/##..#/#.#.#/#..##/#...#/#...#/#...#",
        "O .###./#...#/#...#/#...#/#...#/#...#/.###.",
        "P ####./#...#/#...#/####./#..../#..../#....",
        "Q .###./#...#/#...#/#...#/#.#.#/#..#./.##.#",
        "R ####./#...#/#...#/####./#.#../#..#./#...#",
        "S .####/#..../#..../.###./....#/....#/####.",
        "T #####/..#../..#../..#../..#../..#../..#..",
        "U #...#/#...#/#...#/#...#/#...#/#...#/.###.",
        "V #...#/#...#/#...#/#...#/#...#/.#.#./..#..",
        "W #...#/#...#/#...#/#.#.#/#.#.#/##.##/#...#",
        "X #...#/#...#/.#.#./..#../.#.#./#...#/##.##",
        "Y #...#/#...#/.#.#./..#../..#../..#../..#..",
        "Z #####/....#/...#./..#../.#.../#..../#####",
        "0 .###./#...#/#..##/#.#.#/##..#/#...#/.###.",
        "1 ..#../.##../..#../..#../..#../..#../.###.",
        "2 .###./#...#/....#/...#./..#../.#.../#####",
        "3 ####./....#/....#/.###./....#/....#/####.",
        "4 ...#./..##./.#.#./#..#./#####/...#./...#.",
        "5 #####/#..../####./....#/....#/#...#/.###.",
        "6 ..##./.#.../#..../####./#...#/#...#/.###.",
        "7 #####/....#/...#./..#../.#.../.#.../.#...",
        "8 .###./#...#/#...#/.###./#...#/#...#/.###.",
        "9 .###./#...#/#...#/.####/....#/...#./.##..",
        "  ...../...../...../...../...../...../.....",
        ". ...../...../...../...../...../.##../.##..",
        ", ...../...../...../...../.##../.##../.#...",
        "! ..#../..#../..#../..#../..#../...../..#..",
        "? .###./#...#/....#/...#./..#../...../..#..",
        ": ...../.##../.##../...../.##../.##../.....",
        "- ...../...../...../#####/...../...../.....",
        "+ ...../..#../..#../#####/..#../..#../.....",
        "/ ....#/...#./...#./..#../.#.../.#.../#...."
    };

    static readonly Color32[] FirePalette = BuildPalette();

    RawImage img;
    RectTransform canvasRect;
    Texture2D tex;
    NativeArray<Color32> raw;
    byte[] heat;
    byte[] prevHeat;
    bool[] fuel;
    string text;
    int width;
    int height;
    int cols;
    int rows;
    int cell;
    float timer;
    float introTime;
    uint seed = 1;

    void Start()
    {
        img = GetComponent<RawImage>();
        canvasRect = img.canvas.GetComponent<RectTransform>();
        img.color = new Color(1f, 1f, 1f, 0f);
        SetText(startText);
    }

    void Update()
    {
        UpdateIntro();

        timer += Time.deltaTime * fireSpeed;
        if (timer < 1f) return;
        timer -= 1f;
        Simulate();
        Render();
    }

    void UpdateIntro()
    {
        if (introTime >= introHold + introFade)
        {
            img.color = Color.white;
            return;
        }

        introTime += Mathf.Min(Time.deltaTime, 0.1f);
        float t = introTime - introHold;
        if (t <= 0f) return;

        float a = introFade <= 0f ? 1f : Mathf.SmoothStep(0f, 1f, t / introFade);
        img.color = new Color(1f, 1f, 1f, a);
    }

    public void SetText(string value)
    {
        text = value;
        Draw();
    }

    void Draw()
    {
        cell = dotSize + dotGap;
        cols = Mathf.CeilToInt(canvasRect.rect.width / cell);
        rows = Mathf.CeilToInt(canvasRect.rect.height / cell);
        width = cols * cell;
        height = rows * cell;

        Destroy(tex);
        tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        raw = tex.GetRawTextureData<Color32>();
        heat = new byte[cols * rows];
        prevHeat = new byte[cols * rows];
        fuel = new bool[cols * rows];

        for (int i = 0; i < raw.Length; i++) raw[i] = bgColor;
        for (int cy = 0; cy < rows; cy++)
        {
            for (int cx = 0; cx < cols; cx++)
            {
                WriteDot(cx, cy, gridColor);
            }
        }

        int startX = (cols - (text.Length * Advance - 1)) / 2;
        int startY = (rows - GlyphHeight) / 2;

        for (int i = 0; i < text.Length; i++)
        {
            int glyph = FindGlyph(char.ToUpperInvariant(text[i]));
            if (glyph < 0) continue;

            string glyphRows = Font[glyph];
            int gx0 = startX + i * Advance;
            for (int gy = 0; gy < GlyphHeight; gy++)
            {
                for (int gx = 0; gx < GlyphWidth; gx++)
                {
                    if (glyphRows[2 + gy * RowStride + gx] != '#') continue;
                    int cx = gx0 + gx;
                    int cy = startY + gy;
                    if (cx < 0 || cy < 0 || cx >= cols || cy >= rows) continue;
                    fuel[cy * cols + cx] = true;
                }
            }
        }

        Simulate();
        Render();
        img.texture = tex;
    }

    void Simulate()
    {
        int source = Mathf.Clamp(fireHeat, 0, 255);
        int cooling = Mathf.Max(0, fireCooling);
        int spread = Mathf.Max(0, fireSpread);
        int range = spread * 2 + 1;

        int bottom = (rows - 1) * cols;
        for (int cx = 0; cx < cols; cx++)
        {
            heat[bottom + cx] = fuel[bottom + cx] ? (byte)source : (byte)0;
        }

        for (int cy = rows - 2; cy >= 0; cy--)
        {
            int row = cy * cols;
            int below = (cy + 1) * cols;
            for (int cx = 0; cx < cols; cx++)
            {
                int i = row + cx;
                if (fuel[i])
                {
                    heat[i] = (byte)source;
                    continue;
                }
                int src = cx + Rand(range) - spread + fireWind;
                if (src < 0 || src >= cols) src = cx;
                int h = heat[below + src] - Rand(cooling + 1);
                heat[i] = h > 0 ? (byte)h : (byte)0;
            }
        }
    }

    void Render()
    {
        for (int cy = 0; cy < rows; cy++)
        {
            int row = cy * cols;
            for (int cx = 0; cx < cols; cx++)
            {
                int i = row + cx;
                byte h = heat[i];
                if (h == prevHeat[i]) continue;
                prevHeat[i] = h;
                WriteDot(cx, cy, fuel[i] ? (Color32)logoColor : h > 0 ? FirePalette[h] : (Color32)gridColor);
            }
        }

        tex.Apply(false);
    }

    void WriteDot(int cx, int cy, Color32 color)
    {
        int x0 = cx * cell;
        int y0 = cy * cell;
        for (int y = 0; y < dotSize; y++)
        {
            int row = (height - 1 - (y0 + y)) * width + x0;
            for (int x = 0; x < dotSize; x++) raw[row + x] = color;
        }
    }

    int Rand(int max)
    {
        seed = seed * 1664525u + 1013904223u;
        return (int)((seed >> 16) % (uint)max);
    }

    int FindGlyph(char c)
    {
        for (int i = 0; i < Font.Length; i++)
        {
            if (Font[i][0] == c) return i;
        }
        return -1;
    }

    static Color32[] BuildPalette()
    {
        Color32[] palette = new Color32[256];
        for (int i = 0; i < 256; i++)
        {
            float t = i / 255f * 3f;
            byte r = (byte)(Mathf.Clamp01(t) * 255f);
            byte g = (byte)(Mathf.Clamp01(t - 1f) * 255f);
            byte b = (byte)(Mathf.Clamp01(t - 2f) * 255f);
            palette[i] = new Color32(r, g, b, 255);
        }
        return palette;
    }

    void OnDestroy()
    {
        Destroy(tex);
    }
}
