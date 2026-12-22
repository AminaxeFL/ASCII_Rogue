using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class World : MonoBehaviour
{
    enum Phase { Intro, Menu, Game, Pause }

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
    [SerializeField] float bannerDuration = 3f;
    [SerializeField] Color treeColor = new Color(0.2f, 0.55f, 0.22f, 1f);
    [SerializeField] Color trunkColor = new Color(0.38f, 0.24f, 0.13f, 1f);
    [SerializeField] Color pillarColor = new Color(0.62f, 0.6f, 0.56f, 1f);
    [SerializeField] Color entryColor = new Color(1f, 0.85f, 0.2f, 1f);
    [SerializeField] Color pathColor = new Color(1f, 0.78f, 0.12f, 1f);
    [SerializeField] float propScale = 3f;
    [SerializeField] float treeFadeRadius = 2.5f;
    [SerializeField] float treeFadeAlpha = 0.5f;
    [SerializeField] float cameraZoom = 2.2f;
    [SerializeField] float cameraSmoothTime = 0.45f;
    [SerializeField] float cameraPitch = 0.12f;

    const int GlyphWidth = 5;
    const int GlyphHeight = 7;
    const int Advance = 6;
    const int RowStride = 6;
    const string Title = "DARK VALE";
    const string PauseTitle = "PAUSED";
    static readonly string[] MenuItems = { "NEW GAME", "EXIT" };
    static readonly string[] PauseItems = { "CONTINUE", "QUIT" };
    static readonly string[] LayerNames = { "OUTSIDE", "DUNGEON" };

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
    int[] zbuf;
    int[] fadeMark;
    int fadeStamp;
    int drawZ;
    float drawAlpha = 1f;
    byte[] heat;
    byte[] prevHeat;
    bool[] fuel;
    Color32[] fuelColor;
    bool[] marked;
    Color32[] markColor;
    Color32[] background;
    bool[] walls;
    int[] hashGlyph;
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
    int pauseIndex;
    int playerX;
    int playerY;
    bool[] visible;
    bool[] seen;
    byte[] drawnState;
    int[] cellPx;
    int[] cellPy;
    int[] cellSize;
    int[] cellSpanX;
    int[] cellSpanY;
    int lastPlayerX = -1;
    int lastPlayerY = -1;
    Island island = new Island();
    bool[] mapCells;
    byte[] mapProps;
    bool[] mapPath;
    bool[] underTree;
    int mapWidth;
    int mapHeight;
    int currentLayer;
    int entryIndex = -1;
    bool bannerActive;
    float bannerTime;
    bool cameraFocus;
    float camT;
    float camVel;
    bool pendingUpload;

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
        else if (phase == Phase.Pause)
        {
            UpdatePause();
        }
        else
        {
            UpdateGame();
        }
    }

    void LateUpdate()
    {
        if (!pendingUpload) return;
        pendingUpload = false;
        tex.Apply(false);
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

    void PauseGame()
    {
        phase = Phase.Pause;
        pauseIndex = 0;
        ShowPause();
    }

    void ShowPause()
    {
        Clear();
        DrawPauseText();
        Simulate();
        Render();
    }

    void RefreshPause()
    {
        System.Array.Clear(fuel, 0, fuel.Length);
        DrawPauseText();
        Simulate();
        Render();
    }

    void DrawPauseText()
    {
        int gap = 4;
        int step = GlyphHeight + gap;
        int top = Mathf.RoundToInt(rows * 0.45f);

        DrawText(PauseTitle, CenterX(PauseTitle), rows / 6, menuColor, false);
        for (int i = 0; i < PauseItems.Length; i++)
        {
            bool selected = i == pauseIndex;
            DrawText(PauseItems[i], CenterX(PauseItems[i]), top + step * i, selected ? logoColor : menuColor, selected);
        }
    }

    void UpdatePause()
    {
        Keyboard kb = Keyboard.current;
        if (kb.pKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame)
        {
            ResumeGame();
            return;
        }

        if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
        {
            pauseIndex = (pauseIndex + PauseItems.Length - 1) % PauseItems.Length;
            RefreshPause();
        }
        else if (kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame)
        {
            pauseIndex = (pauseIndex + 1) % PauseItems.Length;
            RefreshPause();
        }
        else if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)
        {
            if (pauseIndex == 0) ResumeGame();
            else QuitToMenu();
            return;
        }

        timer += Time.deltaTime * fireSpeed;
        if (timer < 1f) return;
        timer -= 1f;
        Simulate();
        Render();
    }

    void QuitToMenu()
    {
        menuIndex = 0;
        ShowMenu();
    }

    void ResumeGame()
    {
        phase = Phase.Game;
        RedrawGame();
        if (bannerActive) DrawLayerBanner();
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
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.anisoLevel = 0;
        raw = tex.GetRawTextureData<Color32>();
        zbuf = new int[width * height];
        fadeMark = new int[width * height];
        for (int i = 0; i < zbuf.Length; i++) zbuf[i] = int.MinValue;
        heat = new byte[cols * rows];
        prevHeat = new byte[cols * rows];
        fuel = new bool[cols * rows];
        fuelColor = new Color32[cols * rows];
        marked = new bool[cols * rows];
        markColor = new Color32[cols * rows];
        hashGlyph = GlyphPixels('#');

        background = new Color32[raw.Length];
        for (int i = 0; i < background.Length; i++) background[i] = bgColor;
        for (int cy = 0; cy < rows; cy++)
        {
            for (int cx = 0; cx < cols; cx++)
            {
                WriteDotTo(background, cx, cy, gridColor);
            }
        }

        img.texture = tex;
    }

    void Clear()
    {
        raw.CopyFrom(background);
        for (int i = 0; i < zbuf.Length; i++) zbuf[i] = int.MinValue;
        ResetFireArrays();
    }

    void ResetFireArrays()
    {
        System.Array.Clear(fuel, 0, fuel.Length);
        System.Array.Clear(marked, 0, marked.Length);
        System.Array.Clear(heat, 0, heat.Length);
        System.Array.Clear(prevHeat, 0, prevHeat.Length);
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
        bannerActive = false;
        Clear();
        DrawMenuText();
        Simulate();
        Render();
    }

    void RefreshMenu()
    {
        System.Array.Clear(fuel, 0, fuel.Length);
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
        cameraFocus = false;
        camT = 0f;
        camVel = 0f;
        EnterLayer(1);
    }

    void EnterLayer(int layer)
    {
        currentLayer = layer;
        if (layer == 1)
        {
            island.Generate(dungeon.Width, dungeon.Height);
            mapWidth = island.Width;
            mapHeight = island.Height;
            mapCells = island.Cells;
            mapProps = island.Props;
            mapPath = island.Path;
            playerX = island.StartX;
            playerY = island.StartY;
            entryIndex = island.EntryY * mapWidth + island.EntryX;
        }
        else
        {
            dungeon.Generate();
            mapWidth = dungeon.Width;
            mapHeight = dungeon.Height;
            mapCells = dungeon.Cells;
            mapProps = null;
            mapPath = null;
            RectInt room = dungeon.Rooms[0];
            playerX = room.x + room.width / 2;
            playerY = room.y + room.height / 2;
            entryIndex = -1;
        }

        SetupLayer();
    }

    void SetupLayer()
    {
        int total = mapWidth * mapHeight;
        visible = new bool[total];
        seen = new bool[total];
        walls = new bool[total];
        drawnState = new byte[total];
        cellPx = new int[total];
        cellPy = new int[total];
        cellSize = new int[total];
        cellSpanX = new int[total];
        cellSpanY = new int[total];
        underTree = new bool[total];

        for (int y = 0; y < mapHeight; y++)
        {
            for (int x = 0; x < mapWidth; x++)
            {
                walls[y * mapWidth + x] = IsWall(x, y);
            }
        }

        RebuildProjection();

        Clear();
        lastPlayerX = -1;
        lastPlayerY = -1;
        timer = 0f;
        UpdateVisibility();
        RenderGame();
        ShowLayerBanner();
    }

    void RebuildProjection()
    {
        int total = mapWidth * mapHeight;
        for (int y = 0; y < mapHeight; y++)
        {
            for (int x = 0; x < mapWidth; x++)
            {
                int i = y * mapWidth + x;
                int px;
                int py;
                int size;
                int spanX;
                int spanY;
                Project(x, y, out px, out py, out size);
                SpanFor(y, out spanX, out spanY);
                cellPx[i] = px;
                cellPy[i] = py;
                cellSize[i] = size;
                cellSpanX[i] = spanX;
                cellSpanY[i] = spanY;
            }
        }

        System.Array.Clear(underTree, 0, total);
        if (mapProps != null)
        {
            for (int i = 0; i < total; i++)
            {
                if (mapProps[i] != Island.PropTree) continue;
                int x0;
                int y0;
                int x1;
                int y1;
                TreeBounds(i, out x0, out y0, out x1, out y1);
                for (int j = 0; j < total; j++)
                {
                    if (!mapCells[j]) continue;
                    int cx = cellPx[j];
                    int cy = cellPy[j];
                    if (cx >= x0 && cx <= x1 && cy >= y0 && cy <= y1) underTree[j] = true;
                }
            }
        }
    }

    bool UpdateCamera()
    {
        float target = cameraFocus ? 1f : 0f;
        if (Mathf.Approximately(camT, target) && Mathf.Abs(camVel) < 0.0001f)
        {
            camT = target;
            camVel = 0f;
            return false;
        }

        camT = Mathf.SmoothDamp(camT, target, ref camVel, Mathf.Max(0.01f, cameraSmoothTime));
        if (Mathf.Abs(camT - target) < 0.001f && Mathf.Abs(camVel) < 0.001f)
        {
            camT = target;
            camVel = 0f;
        }
        RebuildProjection();
        return true;
    }

    void ShowLayerBanner()
    {
        bannerTime = bannerDuration;
        bannerActive = true;
        DrawLayerBanner();
    }

    void DrawLayerBanner(bool apply = true)
    {
        ResetFireArrays();
        string text = currentLayer + " " + LayerNames[currentLayer - 1];
        int y = Mathf.Max(2, rows / 12);
        DrawText(text, CenterX(text), y, logoColor, true);
        Simulate();
        Render(apply);
    }

    void RedrawGame(bool apply = true)
    {
        Clear();
        System.Array.Clear(drawnState, 0, drawnState.Length);
        lastPlayerX = -1;
        lastPlayerY = -1;
        UpdateVisibility();
        RenderGame(apply);
    }

    void UpdateGame()
    {
        Keyboard kb = Keyboard.current;
        if (kb.zKey.wasPressedThisFrame)
        {
            cameraFocus = !cameraFocus;
        }

        bool cameraChanged = UpdateCamera();

        if (kb.pKey.wasPressedThisFrame)
        {
            PauseGame();
            return;
        }

        if (bannerActive)
        {
            bannerTime -= Time.deltaTime;
            if (bannerTime <= 0f)
            {
                bannerActive = false;
                cameraChanged = true;
            }
        }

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

        bool moved = false;
        if (dx != 0 || dy != 0)
        {
            int nx = playerX + dx;
            int ny = playerY + dy;
            if (nx >= 0 && ny >= 0 && nx < mapWidth && ny < mapHeight && mapCells[ny * mapWidth + nx])
            {
                playerX = nx;
                playerY = ny;
                if (entryIndex >= 0 && ny * mapWidth + nx == entryIndex)
                {
                    EnterLayer(currentLayer + 1);
                    return;
                }
                moved = true;
            }
        }

        bool full = cameraChanged || (moved && camT > 0f);
        if (full)
        {
            if (moved && camT > 0f) RebuildProjection();
            Clear();
            System.Array.Clear(drawnState, 0, drawnState.Length);
            lastPlayerX = -1;
            lastPlayerY = -1;
            UpdateVisibility();
            if (RenderGame(false))
            {
                if (bannerActive) DrawLayerBanner();
                else pendingUpload = true;
            }
            return;
        }

        if (moved)
        {
            UpdateVisibility();
            RenderGame();
        }

        if (bannerActive)
        {
            timer += Time.deltaTime * fireSpeed;
            if (timer < 1f) return;
            timer -= 1f;
            Simulate();
            Render();
        }
    }

    bool RenderGame(bool apply = true)
    {
        int total = mapWidth * mapHeight;
        int dirtyX0 = width;
        int dirtyY0 = height;
        int dirtyX1 = -1;
        int dirtyY1 = -1;

        if (lastPlayerX >= 0)
        {
            int x0;
            int y0;
            int x1;
            int y1;
            PlayerBounds(lastPlayerX, lastPlayerY, out x0, out y0, out x1, out y1);
            IncludeRect(ref dirtyX0, ref dirtyY0, ref dirtyX1, ref dirtyY1, x0, y0, x1, y1);

            CellBounds(lastPlayerY * mapWidth + lastPlayerX, out x0, out y0, out x1, out y1);
            IncludeRect(ref dirtyX0, ref dirtyY0, ref dirtyX1, ref dirtyY1, x0, y0, x1, y1);

            if (lastPlayerX != playerX || lastPlayerY != playerY)
            {
                IncludeFadeArea(lastPlayerX, lastPlayerY, ref dirtyX0, ref dirtyY0, ref dirtyX1, ref dirtyY1);
                IncludeFadeArea(playerX, playerY, ref dirtyX0, ref dirtyY0, ref dirtyX1, ref dirtyY1);
            }
        }

        CellBounds(playerY * mapWidth + playerX, out int px0, out int py0, out int px1, out int py1);
        IncludeRect(ref dirtyX0, ref dirtyY0, ref dirtyX1, ref dirtyY1, px0, py0, px1, py1);

        for (int i = 0; i < total; i++)
        {
            byte newState;
            if (!seen[i] || (!mapCells[i] && !walls[i] && !HasProp(i))) newState = 0;
            else newState = visible[i] ? (byte)2 : (byte)1;

            if (newState == drawnState[i]) continue;
            drawnState[i] = newState;

            int x0;
            int y0;
            int x1;
            int y1;
            CellBounds(i, out x0, out y0, out x1, out y1);
            IncludeRect(ref dirtyX0, ref dirtyY0, ref dirtyX1, ref dirtyY1, x0, y0, x1, y1);
        }

        if (dirtyX1 < dirtyX0) return false;

        EraseRect(dirtyX0, dirtyY0, dirtyX1, dirtyY1);

        for (int i = 0; i < total; i++)
        {
            if (drawnState[i] == 0) continue;
            int x0;
            int y0;
            int x1;
            int y1;
            CellBounds(i, out x0, out y0, out x1, out y1);
            if (x1 < dirtyX0 || x0 > dirtyX1 || y1 < dirtyY0 || y0 > dirtyY1) continue;
            drawZ = (i / mapWidth) * 100;
            drawAlpha = 1f;
            DrawCell(i);
        }

        int tx;
        int ty;
        int ts;
        Project(playerX, playerY, out tx, out ty, out ts);
        ClearCellPx(playerY * mapWidth + playerX);
        drawZ = playerY * 100 + 50;
        drawAlpha = 1f;
        DrawGlyph('@', tx, ty, Mathf.Max(1, ts - 1), logoColor);
        if (apply) pendingUpload = true;

        lastPlayerX = playerX;
        lastPlayerY = playerY;
        return true;
    }

    void IncludeFadeArea(int cx, int cy, ref int x0, ref int y0, ref int x1, ref int y1)
    {
        int r = Mathf.CeilToInt(treeFadeRadius) + 1;
        for (int y = cy - r; y <= cy + r; y++)
        {
            if (y < 0 || y >= mapHeight) continue;
            for (int x = cx - r; x <= cx + r; x++)
            {
                if (x < 0 || x >= mapWidth) continue;
                int i = y * mapWidth + x;
                if (!HasProp(i)) continue;
                int bx0;
                int by0;
                int bx1;
                int by1;
                CellBounds(i, out bx0, out by0, out bx1, out by1);
                IncludeRect(ref x0, ref y0, ref x1, ref y1, bx0, by0, bx1, by1);
            }
        }
    }

    void IncludeRect(ref int x0, ref int y0, ref int x1, ref int y1, int ax0, int ay0, int ax1, int ay1)
    {
        if (ax0 < x0) x0 = ax0;
        if (ay0 < y0) y0 = ay0;
        if (ax1 > x1) x1 = ax1;
        if (ay1 > y1) y1 = ay1;
    }

    void EraseRect(int x0, int y0, int x1, int y1)
    {
        if (x0 < 0) x0 = 0;
        if (y0 < 0) y0 = 0;
        if (x1 >= width) x1 = width - 1;
        if (y1 >= height) y1 = height - 1;
        if (x0 > x1 || y0 > y1) return;

        for (int y = y0; y <= y1; y++)
        {
            int row = (height - 1 - y) * width;
            for (int x = x0; x <= x1; x++)
            {
                raw[row + x] = background[row + x];
                zbuf[row + x] = int.MinValue;
            }
        }
    }

    bool HasProp(int i)
    {
        return mapProps != null && mapProps[i] != 0;
    }

    byte PropAt(int i)
    {
        return mapProps != null ? mapProps[i] : (byte)0;
    }

    void CellBounds(int i, out int x0, out int y0, out int x1, out int y1)
    {
        int px = cellPx[i];
        int py = cellPy[i];
        int size = cellSize[i];
        byte prop = PropAt(i);

        if (i == entryIndex)
        {
            int scale = Mathf.Max(1, size * 2 / 3);
            int frameW = Mathf.Max(1, scale);
            int gw = GlyphWidth * scale;
            int gh = GlyphHeight * scale;
            x0 = px - gw / 2 - frameW - 1;
            y0 = py - gh / 2 - frameW - 1;
            x1 = px + gw / 2 + frameW + 1;
            y1 = py + gh / 2 + frameW + 1;
        }
        else if (prop == Island.PropTree)
        {
            TreeBounds(i, out x0, out y0, out x1, out y1);
            x0 -= 1;
            y0 -= 1;
            x1 += 1;
            y1 += 1;
        }
        else if (prop == Island.PropPillar)
        {
            int spanX = Mathf.RoundToInt(cellSpanX[i] * propScale);
            int spanY = Mathf.RoundToInt(cellSpanY[i] * propScale);
            x0 = px - spanX - 2;
            y0 = py - spanY * 2 - 4;
            x1 = px + spanX + 2;
            y1 = py + spanY + 2;
        }
        else if (mapCells[i])
        {
            int half = size / 2 + 2;
            x0 = px - half - 1;
            y0 = py - half - 1;
            x1 = px + half + 1;
            y1 = py + half + 1;
        }
        else
        {
            int scale = Mathf.Max(1, size * 2 / 3);
            int gx0 = px - GlyphWidth * scale / 2;
            int gy0 = py - GlyphHeight * scale / 2;
            x0 = gx0 - scale;
            y0 = gy0 - scale;
            x1 = gx0 + GlyphWidth * scale + scale;
            y1 = gy0 + GlyphHeight * scale + scale;
        }
    }

    void PlayerBounds(int wx, int wy, out int x0, out int y0, out int x1, out int y1)
    {
        int px;
        int py;
        int ts;
        Project(wx, wy, out px, out py, out ts);
        int scale = Mathf.Max(1, ts - 1);
        int gx0 = px - GlyphWidth * scale / 2;
        int gy0 = py - GlyphHeight * scale / 2;
        x0 = gx0 - scale;
        y0 = gy0 - scale;
        x1 = gx0 + GlyphWidth * scale + scale;
        y1 = gy0 + GlyphHeight * scale + scale;
    }

    void TreeBounds(int i, out int x0, out int y0, out int x1, out int y1)
    {
        int px = cellPx[i];
        int py = cellPy[i];
        int size = cellSize[i];
        int w = Mathf.Max(size, Mathf.RoundToInt(cellSpanX[i] * propScale));
        int u = Mathf.Max(size, Mathf.RoundToInt(cellSpanY[i] * propScale));
        int trunkH = Mathf.Max(3, Mathf.RoundToInt(u * 0.75f));
        int canopyH = Mathf.Max(6, Mathf.RoundToInt(u * 1.45f));
        int canopyW = Mathf.Max(6, Mathf.RoundToInt(w * 1.05f));
        int bottom = py + Mathf.RoundToInt(u * 0.45f);
        int trunkTop = bottom - trunkH;
        int canopyBottom = trunkTop + Mathf.RoundToInt(u * 0.2f);
        int canopyTop = canopyBottom - canopyH;
        x0 = px - canopyW / 2;
        x1 = px + canopyW / 2;
        y0 = canopyTop;
        y1 = bottom;
    }

    void DrawCell(int i)
    {
        byte state = drawnState[i];
        if (state == 0) return;

        bool lit = state == 2;
        Color32 color = lit ? menuColor : fogColor;
        int px = cellPx[i];
        int py = cellPy[i];
        int size = cellSize[i];
        int spanX = cellSpanX[i];
        int spanY = cellSpanY[i];
        byte prop = PropAt(i);

        if (i == entryIndex)
        {
            ClearCellPx(i);
            DrawEntrance(px, py, size, lit);
        }
        else if (prop == Island.PropTree)
        {
            int cx = i % mapWidth;
            int cy = i / mapWidth;
            int dx = cx - playerX;
            int dy = cy - playerY;
            if (dx * dx + dy * dy <= treeFadeRadius * treeFadeRadius)
            {
                drawAlpha = treeFadeAlpha;
                fadeStamp++;
                if (fadeStamp == int.MaxValue)
                {
                    System.Array.Clear(fadeMark, 0, fadeMark.Length);
                    fadeStamp = 1;
                }
            }
            DrawTree(px, py, size, spanX, spanY, lit);
        }
        else if (prop == Island.PropPillar)
        {
            DrawPillar(px, py, size, spanX, spanY, lit);
        }
        else if (mapCells[i])
        {
            if (i == playerY * mapWidth + playerX) return;
            if (mapPath != null && mapPath[i])
            {
                WriteDotPx(px, py, Mathf.Max(2, size + 2), lit ? pathColor : fogColor);
            }
            else if (!underTree[i])
            {
                WriteDotPx(px, py, size, color);
            }
        }
        else
        {
            DrawWall(px, py, Mathf.Max(1, size * 2 / 3), color);
        }
    }

    void ClearCellPx(int i)
    {
        int px = cellPx[i];
        int py = cellPy[i];
        int size = cellSize[i];
        int half = size / 2 + 2;
        for (int y = py - half; y <= py + half; y++)
        {
            if (y < 0 || y >= height) continue;
            int row = (height - 1 - y) * width;
            for (int x = px - half; x <= px + half; x++)
            {
                if (x < 0 || x >= width) continue;
                raw[row + x] = bgColor;
                zbuf[row + x] = int.MinValue;
            }
        }
    }

    void DrawTree(int px, int py, int size, int spanX, int spanY, bool lit)
    {
        int w = Mathf.Max(size, Mathf.RoundToInt(spanX * propScale));
        int u = Mathf.Max(size, Mathf.RoundToInt(spanY * propScale));
        Color32 trunk = lit ? trunkColor : fogColor;
        Color32 canopy = lit ? treeColor : fogColor;

        int trunkW = Mathf.Max(2, Mathf.RoundToInt(w * 0.22f));
        int trunkH = Mathf.Max(3, Mathf.RoundToInt(u * 0.75f));
        int bottom = py + Mathf.RoundToInt(u * 0.45f);
        int trunkTop = bottom - trunkH;

        int canopyW = Mathf.Max(6, Mathf.RoundToInt(w * 1.05f));
        int canopyH = Mathf.Max(6, Mathf.RoundToInt(u * 1.45f));
        int upperH = Mathf.Max(2, canopyH * 2 / 5);
        int lowerH = canopyH - upperH;
        int canopyBottom = trunkTop + Mathf.RoundToInt(u * 0.2f);
        int canopyTop = canopyBottom - canopyH;
        int upperW = Mathf.Max(4, Mathf.RoundToInt(canopyW * 0.62f));

        WriteRectPx(px - upperW / 2, canopyTop, upperW, upperH + 1, canopy);
        WriteRectPx(px - canopyW / 2, canopyTop + upperH, canopyW, lowerH, canopy);
        WriteRectPx(px - trunkW / 2, trunkTop, trunkW, trunkH, trunk);
    }

    void DrawPillar(int px, int py, int size, int spanX, int spanY, bool lit)
    {
        Color32 color = lit ? pillarColor : fogColor;
        int w = Mathf.Max(size, Mathf.RoundToInt(spanX * propScale));
        int u = Mathf.Max(size, Mathf.RoundToInt(spanY * propScale));
        int capW = Mathf.Max(3, Mathf.RoundToInt(w * 0.28f));
        int shaftW = Mathf.Max(1, Mathf.RoundToInt(w * 0.17f));
        int capH = Mathf.Max(1, Mathf.RoundToInt(u * 0.14f));
        int totalH = Mathf.Max(4, Mathf.RoundToInt(u * 1.5f));
        int bottom = py + Mathf.RoundToInt(u * 0.45f);
        int top = bottom - totalH;
        int shaftH = Mathf.Max(1, totalH - capH * 2);

        WriteRectPx(px - capW / 2, bottom - capH, capW, capH, color);
        WriteRectPx(px - shaftW / 2, top + capH, shaftW, shaftH, color);
        WriteRectPx(px - capW / 2, top, capW, capH, color);
    }

    void DrawEntrance(int px, int py, int size, bool lit)
    {
        Color32 stone = lit ? entryColor : fogColor;
        Color32 wood = lit ? entryColor : fogColor;
        int scale = Mathf.Max(1, size * 2 / 3);
        int frameW = Mathf.Max(1, scale);
        int gw = GlyphWidth * scale;
        int gh = GlyphHeight * scale;
        int left = px - gw / 2 - frameW;
        int right = px + gw / 2;
        int baseY = py - gh / 2 - frameW;
        int frameH = gh + frameW * 2;

        WriteRectPx(left, baseY, frameW, frameH, stone);
        WriteRectPx(right, baseY, frameW, frameH, stone);
        WriteRectPx(left, baseY + frameH - frameW, gw + frameW * 2, frameW, stone);
        DrawGlyph('>', px, py, scale, wood);
    }

    void UpdateVisibility()
    {
        int w = mapWidth;
        int h = mapHeight;
        for (int i = 0; i < visible.Length; i++) visible[i] = false;

        if (currentLayer == 1)
        {
            for (int i = 0; i < visible.Length; i++)
            {
                visible[i] = true;
                seen[i] = true;
            }
            return;
        }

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
                if (!visible[i] || !mapCells[i]) continue;

                for (int oy = -1; oy <= 1; oy++)
                {
                    for (int ox = -1; ox <= 1; ox++)
                    {
                        int nx = cx + ox;
                        int ny = cy + oy;
                        if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                        if (!walls[ny * w + nx]) continue;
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
        if (x < 0 || y < 0 || x >= mapWidth || y >= mapHeight) return false;
        return mapCells[y * mapWidth + x];
    }

    bool IsWall(int x, int y)
    {
        if (x < 0 || y < 0 || x >= mapWidth || y >= mapHeight) return false;
        if (mapCells[y * mapWidth + x]) return false;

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

    void DrawWall(int centerX, int centerY, int scale, Color32 color)
    {
        int gx0 = centerX - GlyphWidth * scale / 2;
        int gy0 = centerY - GlyphHeight * scale / 2;
        for (int i = 0; i < hashGlyph.Length; i += 2)
        {
            WriteDotPx(gx0 + hashGlyph[i] * scale, gy0 + hashGlyph[i + 1] * scale, scale, color);
        }
    }

    void SpanFor(int wy, out int spanX, out int spanY)
    {
        float ty = (wy + 0.5f) / mapHeight - 0.5f;
        float scale = Mathf.Lerp(farScale, nearScale, ty + 0.5f);
        float zoom = Mathf.Lerp(1f, cameraZoom, camT);
        float pxPerCell = (float)width / mapWidth * 0.9f;
        float pyPerCell = (float)height / mapHeight * floorStretch;
        spanX = Mathf.Max(2, Mathf.RoundToInt(pxPerCell * scale * zoom));
        spanY = Mathf.Max(2, Mathf.RoundToInt(pyPerCell * scale * zoom));
    }

    void Project(int wx, int wy, out int px, out int py, out int size)
    {
        float focusX = Mathf.Lerp(mapWidth * 0.5f, playerX + 0.5f, camT);
        float focusY = Mathf.Lerp(mapHeight * 0.5f, playerY + 0.5f, camT);
        float zoom = Mathf.Lerp(1f, cameraZoom, camT);
        float tx = wx + 0.5f - focusX;
        float ty = (wy + 0.5f - focusY) / mapHeight;
        float scale = Mathf.Lerp(farScale, nearScale, (wy + 0.5f) / mapHeight);
        float pxPerCell = (float)width / mapWidth * 0.9f;

        px = Mathf.RoundToInt(width * 0.5f + tx * pxPerCell * scale * zoom);
        py = Mathf.RoundToInt(height * 0.5f + ty * height * (floorStretch * scale * zoom + cameraPitch * camT));
        size = Mathf.Max(1, Mathf.RoundToInt(dotSize * scale * zoom));
    }

    void WriteDotPx(int cx, int cy, int size, Color32 color)
    {
        WriteRectPx(cx - size / 2, cy - size / 2, size, size, color);
    }

    void WriteRectPx(int x0, int y0, int w, int h, Color32 color)
    {
        for (int y = 0; y < h; y++)
        {
            int sy = y0 + y;
            if (sy < 0 || sy >= height) continue;
            int row = (height - 1 - sy) * width;
            for (int x = 0; x < w; x++)
            {
                int sx = x0 + x;
                if (sx < 0 || sx >= width) continue;
                int idx = row + sx;
                if (drawAlpha < 0.999f)
                {
                    if (fadeMark[idx] == fadeStamp) continue;
                    fadeMark[idx] = fadeStamp;
                    Color32 under = raw[idx];
                    int a = Mathf.RoundToInt(drawAlpha * 255f);
                    int inv = 255 - a;
                    raw[idx] = new Color32(
                        (byte)((color.r * a + under.r * inv) / 255),
                        (byte)((color.g * a + under.g * inv) / 255),
                        (byte)((color.b * a + under.b * inv) / 255),
                        255);
                    continue;
                }
                if (drawZ < zbuf[idx]) continue;
                zbuf[idx] = drawZ;
                raw[idx] = color;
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
                    int ci = cy * cols + cx;
                    marked[ci] = true;
                    markColor[ci] = color;
                    if (solid)
                    {
                        fuel[ci] = true;
                        fuelColor[ci] = color;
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

    void Render(bool apply = true)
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
                WriteDot(cx, cy, fuel[i] ? fuelColor[i] : marked[i] ? markColor[i] : h > 0 ? FirePalette[h] : (Color32)gridColor);
            }
        }

        if (apply) pendingUpload = true;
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

    void WriteDotTo(Color32[] target, int cx, int cy, Color32 color)
    {
        int x0 = cx * cell;
        int y0 = cy * cell;
        for (int y = 0; y < dotSize; y++)
        {
            int row = (height - 1 - (y0 + y)) * width + x0;
            for (int x = 0; x < dotSize; x++) target[row + x] = color;
        }
    }

    int[] GlyphPixels(char c)
    {
        int glyph = FindGlyph(c);
        if (glyph < 0) return new int[0];

        string glyphRows = Font[glyph];
        int count = 0;
        for (int gy = 0; gy < GlyphHeight; gy++)
        {
            for (int gx = 0; gx < GlyphWidth; gx++)
            {
                if (glyphRows[2 + gy * RowStride + gx] == '#') count++;
            }
        }

        int[] pixels = new int[count * 2];
        int p = 0;
        for (int gy = 0; gy < GlyphHeight; gy++)
        {
            for (int gx = 0; gx < GlyphWidth; gx++)
            {
                if (glyphRows[2 + gy * RowStride + gx] != '#') continue;
                pixels[p++] = gx;
                pixels[p++] = gy;
            }
        }
        return pixels;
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
