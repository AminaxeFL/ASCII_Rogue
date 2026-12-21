using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class World : MonoBehaviour
{
    enum Phase { Intro, Menu, Game }

    [SerializeField] Dungeon dungeon;
    [SerializeField] string startText = "DarkVale";
    [SerializeField] int dotSize = 2;
    [SerializeField] int dotGap = 1;
    [SerializeField] float fireSpeed = 20f;
    [SerializeField] int fireHeat = 255;
    [SerializeField] int fireCooling = 12;
    [SerializeField] int fireSpread = 1;
    [SerializeField] int fireWind = 0;
    [SerializeField] Color logoColor = Color.white;
    [SerializeField] Color menuColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    [SerializeField] Color gridColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    [SerializeField] Color bgColor = Color.black;
    [SerializeField] float introHold = 3f;
    [SerializeField] float introFade = 3f;
    [SerializeField] float farScale = 0.55f;
    [SerializeField] float nearScale = 1.15f;
    [SerializeField] float floorStretch = 0.85f;
    [SerializeField] int viewRadius = 8;
    [SerializeField] Color fogColor = new Color(0.25f, 0.25f, 0.25f, 1f);

    const int GlyphWidth = 5;
    const int GlyphHeight = 7;
    const int Advance = 6;
    const int RowStride = 6;
    const string Title = "DARK VALE";
    static readonly string[] MenuItems = { "NEW GAME", "EXIT" };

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
        "# .#.#./.#.#./#####/.#.#./#####/.#.#./.#.#.",
        "/ ....#/...#./...#./..#../.#.../.#.../#....",
        "@ .###./#...#/#.###/#.#.#/#.###/#..../.###.",
        "> .#.../..#../...#./....#/...#./..#../.#..."
    };

    static readonly Color32[] FirePalette = BuildPalette();

    RawImage img;
    RectTransform canvasRect;
    Texture2D tex;
    NativeArray<Color32> raw;
    byte[] heat;
    byte[] prevHeat;
    bool[] fuel;
    Color32[] fuelColor;
    int width;
    int height;
    int cols;
    int rows;
    int cell;
    float timer;
    float introTime;
    uint seed = 1;
    Phase phase = Phase.Intro;
    int menuIndex;
    int playerX;
    int playerY;
    bool[] visible;
    bool[] seen;

    void Start()
    {
        img = GetComponent<RawImage>();
        canvasRect = img.canvas.GetComponent<RectTransform>();
        img.color = new Color(1f, 1f, 1f, 0f);
        Build();
        ShowLogo();
    }

    void Update()
    {
        if (phase == Phase.Intro)
        {
            Keyboard kb = Keyboard.current;
            if (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame)
            {
                img.color = Color.white;
                introTime = introHold + introFade;
                ShowMenu();
                return;
            }

            UpdateIntro();
            if (phase != Phase.Intro) return;

            timer += Time.deltaTime * fireSpeed;
            if (timer < 1f) return;
            timer -= 1f;
            Simulate();
            Render();
        }
        else if (phase == Phase.Menu)
        {
            UpdateMenu();
        }
        else
        {
            UpdateGame();
        }
    }

    void UpdateIntro()
    {
        if (introTime >= introHold + introFade)
        {
            img.color = Color.white;
            ShowMenu();
            return;
        }

        introTime += Mathf.Min(Time.deltaTime, 0.1f);
        float t = introTime - introHold;
        if (t <= 0f) return;

        float a = introFade <= 0f ? 1f : Mathf.SmoothStep(0f, 1f, t / introFade);
        img.color = new Color(1f, 1f, 1f, a);
    }

    void UpdateMenu()
    {
        Keyboard kb = Keyboard.current;
        if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
        {
            menuIndex = (menuIndex + MenuItems.Length - 1) % MenuItems.Length;
            RefreshMenu();
        }
        else if (kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame)
        {
            menuIndex = (menuIndex + 1) % MenuItems.Length;
            RefreshMenu();
        }
        else if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)
        {
            if (menuIndex == 0) StartGame();
            else ExitGame();
            return;
        }

        if (phase != Phase.Menu) return;

        timer += Time.deltaTime * fireSpeed;
        if (timer < 1f) return;
        timer -= 1f;
        Simulate();
        Render();
    }

    void Build()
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
        fuelColor = new Color32[cols * rows];
        img.texture = tex;
    }

    void Clear()
    {
        for (int i = 0; i < raw.Length; i++) raw[i] = bgColor;
        for (int i = 0; i < fuel.Length; i++)
        {
            fuel[i] = false;
            heat[i] = 0;
            prevHeat[i] = 0;
        }
        for (int cy = 0; cy < rows; cy++)
        {
            for (int cx = 0; cx < cols; cx++)
            {
                WriteDot(cx, cy, gridColor);
            }
        }
    }

    void ShowLogo()
    {
        Clear();
        DrawText(startText, CenterX(startText), CenterY(), logoColor, true);
        Simulate();
        Render();
    }

    void ShowMenu()
    {
        phase = Phase.Menu;
        Clear();
        DrawMenuText();
        Simulate();
        Render();
    }

    void RefreshMenu()
    {
        Clear();
        DrawMenuText();
        Simulate();
        Render();
    }

    void DrawMenuText()
    {
        int gap = 4;
        int step = GlyphHeight + gap;
        int top = Mathf.RoundToInt(rows * 0.45f);

        DrawText(Title, CenterX(Title), rows / 6, menuColor, false);
        for (int i = 0; i < MenuItems.Length; i++)
        {
            bool selected = i == menuIndex;
            DrawText(MenuItems[i], CenterX(MenuItems[i]), top + step * i, selected ? logoColor : menuColor, selected);
        }
    }

    void StartGame()
    {
        phase = Phase.Game;
        dungeon.Generate();

        RectInt room = dungeon.Rooms[0];
        playerX = room.x + room.width / 2;
        playerY = room.y + room.height / 2;
        visible = new bool[dungeon.Width * dungeon.Height];
        seen = new bool[dungeon.Width * dungeon.Height];
        UpdateVisibility();
        RenderGame();
    }

    void UpdateGame()
    {
        Keyboard kb = Keyboard.current;
        int dx = 0;
        int dy = 0;

        if (kb.iKey.wasPressedThisFrame) dy -= 1;
        if (kb.kKey.wasPressedThisFrame) dy += 1;
        if (kb.jKey.wasPressedThisFrame) dx -= 1;
        if (kb.lKey.wasPressedThisFrame) dx += 1;
        if (kb.uKey.wasPressedThisFrame) { dx -= 1; dy -= 1; }
        if (kb.oKey.wasPressedThisFrame) { dx += 1; dy -= 1; }
        if (kb.mKey.wasPressedThisFrame) { dx -= 1; dy += 1; }
        if (kb.commaKey.wasPressedThisFrame) { dx += 1; dy += 1; }
        if (dx == 0 && dy == 0) return;

        int nx = playerX + dx;
        int ny = playerY + dy;
        if (nx < 0 || ny < 0 || nx >= dungeon.Width || ny >= dungeon.Height) return;
        if (!dungeon.Cells[ny * dungeon.Width + nx]) return;

        playerX = nx;
        playerY = ny;
        UpdateVisibility();
        RenderGame();
    }

    void RenderGame()
    {
        Clear();

        int w = dungeon.Width;
        int h = dungeon.Height;
        bool[] cells = dungeon.Cells;

        for (int cy = 0; cy < h; cy++)
        {
            for (int cx = 0; cx < w; cx++)
            {
                int i = cy * w + cx;
                if (!seen[i]) continue;

                bool floor = cells[i];
                if (!floor && !IsWall(cx, cy)) continue;

                int px;
                int py;
                int size;
                Project(cx, cy, out px, out py, out size);
                Color32 color = visible[i] ? menuColor : fogColor;
                if (floor) WriteDotPx(px, py, size, color);
                else DrawGlyph('#', px, py, Mathf.Max(1, size * 2 / 3), color);
            }
        }

        int tx;
        int ty;
        int ts;
        Project(playerX, playerY, out tx, out ty, out ts);
        DrawGlyph('@', tx, ty, Mathf.Max(1, ts - 1), logoColor);
        tex.Apply(false);
    }

    /* GRID, CELL, RAYCAST, UPDATE, VISIBILITY:
       Fog of war: reveal cells inside the view radius when a wall-free line exists. */
    void UpdateVisibility()
    {
        int w = dungeon.Width;
        int h = dungeon.Height;
        for (int i = 0; i < visible.Length; i++) visible[i] = false;

        int r2 = viewRadius * viewRadius;
        for (int cy = playerY - viewRadius; cy <= playerY + viewRadius; cy++)
        {
            if (cy < 0 || cy >= h) continue;
            for (int cx = playerX - viewRadius; cx <= playerX + viewRadius; cx++)
            {
                if (cx < 0 || cx >= w) continue;
                int dx = cx - playerX;
                int dy = cy - playerY;
                if (dx * dx + dy * dy > r2) continue;
                if (!HasLineOfSight(playerX, playerY, cx, cy)) continue;

                int i = cy * w + cx;
                visible[i] = true;
                seen[i] = true;
            }
        }

        for (int cy = 0; cy < h; cy++)
        {
            for (int cx = 0; cx < w; cx++)
            {
                int i = cy * w + cx;
                if (!visible[i] || !dungeon.Cells[i]) continue;

                for (int oy = -1; oy <= 1; oy++)
                {
                    for (int ox = -1; ox <= 1; ox++)
                    {
                        int nx = cx + ox;
                        int ny = cy + oy;
                        if (!IsWall(nx, ny)) continue;
                        int ni = ny * w + nx;
                        visible[ni] = true;
                        seen[ni] = true;
                    }
                }
            }
        }
    }

    bool HasLineOfSight(int x0, int y0, int x1, int y1)
    {
        int dx = Mathf.Abs(x1 - x0);
        int dy = Mathf.Abs(y1 - y0);
        int sx = x0 < x1 ? 1 : -1;
        int sy = y0 < y1 ? 1 : -1;
        int err = dx - dy;

        int x = x0;
        int y = y0;
        while (x != x1 || y != y1)
        {
            if (!(x == x0 && y == y0) && !IsFloor(x, y)) return false;

            int e2 = err * 2;
            int stepX = 0;
            int stepY = 0;
            if (e2 > -dy) { err -= dy; stepX = sx; }
            if (e2 < dx) { err += dx; stepY = sy; }

            if (stepX != 0 && stepY != 0 && !IsFloor(x + stepX, y) && !IsFloor(x, y + stepY)) return false;
            x += stepX;
            y += stepY;
        }
        return true;
    }

    bool IsFloor(int x, int y)
    {
        if (x < 0 || y < 0 || x >= dungeon.Width || y >= dungeon.Height) return false;
        return dungeon.Cells[y * dungeon.Width + x];
    }

    bool IsWall(int x, int y)
    {
        if (x < 0 || y < 0 || x >= dungeon.Width || y >= dungeon.Height) return false;
        if (dungeon.Cells[y * dungeon.Width + x]) return false;

        for (int oy = -1; oy <= 1; oy++)
        {
            for (int ox = -1; ox <= 1; ox++)
            {
                if (ox == 0 && oy == 0) continue;
                if (IsFloor(x + ox, y + oy)) return true;
            }
        }
        return false;
    }

    void DrawGlyph(char c, int centerX, int centerY, int scale, Color32 color)
    {
        int glyph = FindGlyph(c);
        if (glyph < 0) return;

        string glyphRows = Font[glyph];
        int gx0 = centerX - GlyphWidth * scale / 2;
        int gy0 = centerY - GlyphHeight * scale / 2;
        for (int gy = 0; gy < GlyphHeight; gy++)
        {
            for (int gx = 0; gx < GlyphWidth; gx++)
            {
                if (glyphRows[2 + gy * RowStride + gx] != '#') continue;
                WriteDotPx(gx0 + gx * scale, gy0 + gy * scale, scale, color);
            }
        }
    }

    void Project(int wx, int wy, out int px, out int py, out int size)
    {
        float tx = wx + 0.5f - dungeon.Width * 0.5f;
        float ty = (wy + 0.5f) / dungeon.Height - 0.5f;
        float scale = Mathf.Lerp(farScale, nearScale, ty + 0.5f);
        float pxPerCell = (float)width / dungeon.Width * 0.9f;

        px = Mathf.RoundToInt(width * 0.5f + tx * pxPerCell * scale);
        py = Mathf.RoundToInt(height * 0.5f + ty * height * floorStretch * scale);
        size = Mathf.Max(1, Mathf.RoundToInt(dotSize * scale));
    }

    void WriteDotPx(int cx, int cy, int size, Color32 color)
    {
        int x0 = cx - size / 2;
        int y0 = cy - size / 2;
        for (int y = 0; y < size; y++)
        {
            int sy = y0 + y;
            if (sy < 0 || sy >= height) continue;
            int row = (height - 1 - sy) * width;
            for (int x = 0; x < size; x++)
            {
                int sx = x0 + x;
                if (sx < 0 || sx >= width) continue;
                raw[row + sx] = color;
            }
        }
    }

    void ExitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    void DrawText(string s, int startX, int startY, Color32 color, bool solid)
    {
        for (int i = 0; i < s.Length; i++)
        {
            int glyph = FindGlyph(char.ToUpperInvariant(s[i]));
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
                    if (solid)
                    {
                        fuel[cy * cols + cx] = true;
                        fuelColor[cy * cols + cx] = color;
                    }
                    WriteDot(cx, cy, color);
                }
            }
        }
    }

    int CenterX(string s)
    {
        int visualWidth = s.Length * Advance - (Advance - GlyphWidth);
        return Mathf.RoundToInt((cols - visualWidth) * 0.5f);
    }

    int CenterY()
    {
        return Mathf.RoundToInt((rows - GlyphHeight) * 0.5f);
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
                WriteDot(cx, cy, fuel[i] ? fuelColor[i] : h > 0 ? FirePalette[h] : (Color32)gridColor);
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
