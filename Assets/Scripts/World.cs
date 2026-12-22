using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class World : MonoBehaviour
{
    enum Phase { Intro, Menu, Game, Pause, Dead }

    [SerializeField] Dungeon dungeon;
    [SerializeField] Health health;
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
    [SerializeField] float autoStepDelay = 0.07f;
    [SerializeField] Color hudColor = new Color(0.055f, 0.06f, 0.075f, 1f);
    [SerializeField] Color hudTextColor = new Color(0.9f, 0.9f, 0.9f, 1f);
    [SerializeField] Color hudShadowColor = new Color(0f, 0f, 0f, 1f);
    [SerializeField] Color enemyColor = new Color(0.82f, 0.26f, 0.2f, 1f);

    const int GlyphWidth = 5;
    const int GlyphHeight = 7;
    const int Advance = 6;
    const int RowStride = 6;
    const string Title = "Dark Vale";
    const string PauseTitle = "PAUSED";
    static readonly string[] MenuItems = { "NEW GAME", "EXIT" };
    static readonly string[] PauseItems = { "CONTINUE", "QUIT" };

    const int PlayerAccuracy = 7;
    const int PlayerEvasion = 4;
    const int PlayerArmour = 1;
    const int PlayerDamageSides = 6;
    const int RegenTurns = 10;

    static readonly int[] DirX = { 1, -1, 0, 0, 1, 1, -1, -1 };
    static readonly int[] DirY = { 0, 0, 1, -1, 1, -1, 1, -1 };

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
        "> .#.../..#../...#./....#/...#./..#../.#...",
        "< ...#./..#../.#.../....#/.#.../..#../...#.",
        "k #..../#..../#..#./#.#../##.../#.#../#..#.",
        "r ...../...../#.##./##..#/#..../#..../#....",
        "b #..../#..../#.##./##..#/#...#/#...#/.###.",
        "g ...../.###./#...#/#...#/.####/....#/.###.",
        "s ...../...../.####/#..../.###./....#/####.",
        "z ...../...../#####/...#./..#../.#.../#####",
        "i ..#../...../.##../..#../..#../..#../.###.",
        "o ...../...../.###./#...#/#...#/#...#/.###."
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
    int hatchIndex = -1;
    int stairIndex = -1;
    int islandEntryIndex = -1;
    List<bool[]> dungeonMaps = new List<bool[]>();
    List<int> dungeonHatches = new List<int>();
    List<int> dungeonStairs = new List<int>();
    bool bannerActive;
    float bannerTime;
    bool cameraFocus;
    float camT;
    float camVel;
    bool pendingUpload;
    bool autoExplore;
    float autoTimer;
    bool autoEntrySeen;
    bool autoHatchSeen;
    bool autoStairSeen;
    int[] autoPrev;
    int[] autoQueue;
    int holdX;
    int holdY;
    float holdTime;
    float holdRepeat;
    const float holdDelay = 0.25f;
    const float holdInterval = 0.11f;
    List<Enemy> enemies = new List<Enemy>();
    byte[] monsterDrawn;
    int[] enemyPrev;
    int[] enemyQueue;
    int[] enemyDist;
    int regenCounter;
    List<string> log = new List<string>();
    bool logDirty;
    bool resting;
    float restTimer;
    const float restStep = 0.05f;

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
        else if (phase == Phase.Dead)
        {
            UpdateDead();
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
        autoExplore = false;
        resting = false;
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
        int top = Mathf.RoundToInt(rows * 0.56f);

        DrawLogo();

        for (int i = 0; i < MenuItems.Length; i++)
        {
            bool selected = i == menuIndex;
            DrawText(MenuItems[i], CenterX(MenuItems[i]), top + step * i, selected ? logoColor : menuColor, selected);
        }
    }


    void DrawLogo()
    {
        string text = Title;
        float xh = height * 0.062f;
        float baseline = height * 0.40f;
        int pen = Mathf.Max(2, Mathf.RoundToInt(xh / 9.5f));

        float units = 0f;
        for (int i = 0; i < text.Length; i++) units += LogoWidth(text[i]);
        if (units <= 0f) return;

        float em = width * 0.46f / units;
        float left = (width - units * em) * 0.5f;

        drawAlpha = 1f;
        drawZ = int.MaxValue;

        float x = left;
        for (int i = 0; i < text.Length; i++)
        {
            char ch = text[i];
            float advance = LogoWidth(ch) * em;
            float[][] glyph = LogoGlyph(ch);

            if (glyph == null)
            {
                x += advance;
                continue;
            }

            float phase = i * 1.71f + 0.29f;
            float jy = (LogoHash(i * 29 + 11) - 0.5f) * xh * 0.04f;
            float js = 0.99f + LogoHash(i * 7 + 3) * 0.02f;

            for (int p = 0; p < glyph.Length; p++)
                LogoCurve(x, baseline + jy, em * js, pen, phase + p * 0.53f, glyph[p]);

            x += advance;
        }
    }

    static float LogoWidth(char c)
    {
        switch (c)
        {
            case 'd': return 1.06f;
            case 'a': return 1.00f;
            case 'r': return 0.76f;
            case 'k': return 1.12f;
            case 'l': return 0.94f;
            case 'e': return 0.87f;
            case 'D': return 1.00f;
            case 'V': return 1.10f;
            default: return 0.36f;
        }
    }

    static readonly float[][] GlyphD =
    {
        new float[] { 0.20f, 0.95f, 0.26f, 1.22f, 0.34f, 1.40f, 0.46f, 1.44f, 0.54f, 1.28f, 0.48f, 1.02f, 0.40f, 0.64f, 0.36f, 0.22f, 0.40f, 0.04f, 0.50f, 0.02f, 0.60f, 0.10f },
        new float[] { 0.38f, 0.64f, 0.24f, 0.66f, 0.14f, 0.48f, 0.12f, 0.24f, 0.20f, 0.06f, 0.34f, 0.02f, 0.46f, 0.14f, 0.48f, 0.40f, 0.44f, 0.64f },
    };

    static readonly float[][] GlyphA =
    {
        new float[] { 0.36f, 0.98f, 0.22f, 1.00f, 0.11f, 0.82f, 0.09f, 0.54f, 0.13f, 0.26f, 0.24f, 0.07f, 0.37f, 0.04f, 0.46f, 0.20f, 0.47f, 0.50f, 0.45f, 0.80f, 0.39f, 0.96f },
        new float[] { 0.00f, 0.00f, 0.08f, 0.44f, 0.16f, 0.84f, 0.26f, 1.00f },
        new float[] { 0.47f, 0.94f, 0.49f, 0.62f, 0.49f, 0.28f, 0.52f, 0.06f, 0.64f, 0.02f, 0.76f, 0.10f },
    };

    static readonly float[][] GlyphR =
    {
        new float[] { 0.12f, 1.00f, 0.11f, 0.60f, 0.10f, 0.20f, 0.11f, 0.04f, 0.22f, 0.02f, 0.34f, 0.10f },
        new float[] { 0.14f, 0.72f, 0.26f, 0.93f, 0.42f, 1.00f, 0.54f, 0.95f, 0.60f, 0.84f },
    };

    static readonly float[][] GlyphK =
    {
        new float[] { 0.20f, 0.95f, 0.26f, 1.22f, 0.34f, 1.40f, 0.46f, 1.44f, 0.54f, 1.28f, 0.48f, 1.02f, 0.40f, 0.64f, 0.36f, 0.22f, 0.40f, 0.04f, 0.50f, 0.02f, 0.60f, 0.10f },
        new float[] { 0.40f, 0.30f, 0.52f, 0.62f, 0.64f, 0.90f, 0.72f, 1.00f, 0.78f, 0.92f },
        new float[] { 0.42f, 0.32f, 0.56f, 0.24f, 0.68f, 0.14f, 0.74f, 0.06f, 0.84f, 0.02f, 0.94f, 0.10f },
    };

    static readonly float[][] GlyphL =
    {
        new float[] { 0.20f, 0.95f, 0.26f, 1.22f, 0.34f, 1.40f, 0.46f, 1.44f, 0.54f, 1.28f, 0.48f, 1.02f, 0.40f, 0.64f, 0.36f, 0.22f, 0.40f, 0.04f, 0.50f, 0.02f, 0.60f, 0.10f },
    };

    static readonly float[][] GlyphE =
    {
        new float[] { 0.00f, 0.00f, 0.10f, 0.50f, 0.20f, 0.88f, 0.32f, 1.00f, 0.42f, 0.90f, 0.42f, 0.72f, 0.32f, 0.56f, 0.18f, 0.48f, 0.10f, 0.32f, 0.12f, 0.14f, 0.24f, 0.04f, 0.40f, 0.06f, 0.52f, 0.20f, 0.64f, 0.16f },
    };

    static readonly float[][] GlyphCapD =
    {
        new float[] { 0.10f, 1.58f, 0.08f, 1.00f, 0.08f, 0.40f, 0.10f, 0.06f, 0.22f, 0.00f },
        new float[] { 0.12f, 1.58f, 0.40f, 1.56f, 0.66f, 1.26f, 0.80f, 0.84f, 0.76f, 0.40f, 0.56f, 0.10f, 0.32f, 0.00f, 0.14f, 0.04f },
    };

    static readonly float[][] GlyphCapV =
    {
        new float[] { 0.02f, 1.58f, 0.10f, 1.20f, 0.28f, 0.50f, 0.44f, 0.02f },
        new float[] { 0.44f, 0.02f, 0.56f, 0.06f, 0.66f, 0.50f, 0.80f, 1.20f, 0.90f, 1.58f, 0.98f, 1.46f },
    };

    static float[][] LogoGlyph(char c)
    {
        switch (c)
        {
            case 'd': return GlyphD;
            case 'a': return GlyphA;
            case 'r': return GlyphR;
            case 'k': return GlyphK;
            case 'l': return GlyphL;
            case 'e': return GlyphE;
            case 'D': return GlyphCapD;
            case 'V': return GlyphCapV;
            default: return null;
        }
    }

    static readonly float[] LogoU = new float[48];
    static readonly float[] LogoV = new float[48];

    const float LogoSlant = 0.26f;

    void LogoCurve(float ox, float oy, float em, int pen, float phase, float[] uv, bool taperStart = true, bool taperEnd = true)
    {
        int n = uv.Length / 2;
        if (n < 2) return;
        if (n > LogoU.Length) n = LogoU.Length;

        for (int i = 0; i < n; i++)
        {
            LogoU[i] = uv[i * 2];
            LogoV[i] = uv[i * 2 + 1];
        }

        if (n == 2)
        {
            LogoU[3] = LogoU[1];
            LogoV[3] = LogoV[1];
            LogoU[2] = LogoU[1];
            LogoV[2] = LogoV[1];
            LogoU[1] = LogoU[0];
            LogoV[1] = LogoV[0];
            n = 4;
        }

        float total = 0f;
        for (int i = 0; i < n - 1; i++)
        {
            float du = (LogoU[i + 1] - LogoU[i]) * em;
            float dv = (LogoV[i + 1] - LogoV[i]) * em;
            total += Mathf.Sqrt(du * du + dv * dv);
        }
        if (total < 1f) return;

        float walked = 0f;

        for (int i = 0; i < n - 1; i++)
        {
            int i0 = i > 0 ? i - 1 : 0;
            int i3 = i + 2 < n ? i + 2 : n - 1;

            float a0 = LogoU[i0], b0 = LogoV[i0];
            float a1 = LogoU[i], b1 = LogoV[i];
            float a2 = LogoU[i + 1], b2 = LogoV[i + 1];
            float a3 = LogoU[i3], b3 = LogoV[i3];

            float su = (a2 - a1) * em;
            float sv = (b2 - b1) * em;
            float segLen = Mathf.Sqrt(su * su + sv * sv);
            int steps = Mathf.Max(2, Mathf.RoundToInt(segLen / 1.2f));

            for (int k = 0; k <= steps; k++)
            {
                float t = (float)k / steps;
                float tn = Mathf.Min(1f, t + 0.02f);

                float u = LogoCatmull(a0, a1, a2, a3, t);
                float v = LogoCatmull(b0, b1, b2, b3, t);
                float du = LogoCatmull(a0, a1, a2, a3, tn) - u;
                float dv = LogoCatmull(b0, b1, b2, b3, tn) - v;

                float len = Mathf.Sqrt(du * du * em * em + dv * dv * em * em);
                if (len < 0.0001f) continue;

                float vert = Mathf.Abs(dv) / (len / em);
                float down = dv < 0f ? 1f : 0f;
                float nib = 0.32f + 0.92f * vert * (0.70f + 0.58f * down);

                float g = (walked + segLen * t) / total;
                float press = 0.78f + 0.42f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp01(g)), 0.8f);

                float edge = 1f;
                if (taperStart && g < 0.05f) edge = 0.50f + g / 0.05f * 0.50f;
                else if (taperEnd && g > 0.88f) edge = 0.28f + (1f - g) / 0.12f * 0.72f;

                float grain = 0.95f + LogoHash(Mathf.RoundToInt(phase * 977f) + Mathf.RoundToInt(g * 733f)) * 0.10f;

                float w = pen * nib * press * edge * grain;
                LogoDisc(ox + u * em + LogoSlant * v * em, oy - v * em, w);
            }

            walked += segLen;
        }
    }

    static float LogoCatmull(float p0, float p1, float p2, float p3, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;
        return 0.5f * (2f * p1 + (-p0 + p2) * t
            + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2
            + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
    }

    void LogoDisc(float x, float y, float size)
    {
        float r = Mathf.Max(0.6f, size * 0.5f);
        int ir = Mathf.CeilToInt(r);
        int cx = Mathf.RoundToInt(x);
        int cy = Mathf.RoundToInt(y);

        for (int dy = -ir; dy <= ir; dy++)
        {
            float inside = r * r - (float)dy * dy;
            if (inside <= 0f) continue;
            int span = Mathf.FloorToInt(Mathf.Sqrt(inside));
            LogoPx(cx - span, cy + dy, span * 2 + 1, 1);
        }
    }

    void LogoPx(int x, int y, int w, int h)
    {
        WriteRectPx(x, y, w, h, logoColor);

        int cx0 = Mathf.Max(0, x / cell);
        int cy0 = Mathf.Max(0, y / cell);
        int cx1 = Mathf.Min(cols - 1, (x + w - 1) / cell);
        int cy1 = Mathf.Min(rows - 1, (y + h - 1) / cell);

        for (int cy = cy0; cy <= cy1; cy++)
        {
            int row = cy * cols;
            for (int cx = cx0; cx <= cx1; cx++)
            {
                int ci = row + cx;
                marked[ci] = true;
                markColor[ci] = logoColor;
                fuel[ci] = true;
                fuelColor[ci] = logoColor;
            }
        }
    }

    static float LogoHash(int n)
    {
        unchecked
        {
            uint x = (uint)n * 2654435761u;
            x ^= x >> 13;
            x *= 1274126177u;
            x ^= x >> 16;
            return x / 4294967295f;
        }
    }

    void StartGame()
    {
        phase = Phase.Game;
        cameraFocus = false;
        camT = 0f;
        camVel = 0f;
        regenCounter = 0;
        resting = false;
        log.Clear();
        if (health != null) health.Heal(health.Max);
        island = new Island();
        dungeonMaps.Clear();
        dungeonHatches.Clear();
        dungeonStairs.Clear();
        EnterLayer(1);
    }

    void EnterLayer(int layer, int spawnIndex = -1)
    {
        autoExplore = false;
        resting = false;
        currentLayer = layer;
        AddLog(layer == 1 ? "You are outside." : "You enter level " + (layer - 1) + ".");
        if (layer == 1)
        {
            if (island.Cells == null) island.Generate(dungeon.Width, dungeon.Height);
            mapWidth = island.Width;
            mapHeight = island.Height;
            mapCells = island.Cells;
            mapProps = island.Props;
            mapPath = island.Path;
            entryIndex = island.EntryY * mapWidth + island.EntryX;
            islandEntryIndex = entryIndex;
            hatchIndex = -1;
            stairIndex = -1;
            int start = spawnIndex >= 0 ? spawnIndex : island.StartY * mapWidth + island.StartX;
            playerX = start % mapWidth;
            playerY = start / mapWidth;
        }
        else
        {
            int level = layer - 2;
            while (dungeonMaps.Count <= level)
            {
                dungeon.Generate();
                RectInt first = dungeon.Rooms[0];
                RectInt last = dungeon.Rooms[Mathf.Max(0, dungeon.RoomCount - 1)];
                dungeonMaps.Add(dungeon.Cells);
                dungeonStairs.Add((first.y + first.height / 2) * dungeon.Width + first.x + first.width / 2);
                dungeonHatches.Add((last.y + last.height / 2) * dungeon.Width + last.x + last.width / 2);
            }
            mapWidth = dungeon.Width;
            mapHeight = dungeon.Height;
            mapCells = dungeonMaps[level];
            mapProps = null;
            mapPath = null;
            entryIndex = -1;
            hatchIndex = dungeonHatches[level];
            stairIndex = dungeonStairs[level];
            int spawn = spawnIndex >= 0 ? spawnIndex : stairIndex;
            playerX = spawn % mapWidth;
            playerY = spawn / mapWidth;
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
        autoPrev = new int[total];
        autoQueue = new int[total];
        monsterDrawn = new byte[total];
        enemyPrev = new int[total];
        enemyQueue = new int[total];
        enemyDist = new int[total];
        enemies.Clear();

        for (int y = 0; y < mapHeight; y++)
        {
            for (int x = 0; x < mapWidth; x++)
            {
                walls[y * mapWidth + x] = IsWall(x, y);
            }
        }

        RebuildProjection();
        SpawnEnemies();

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
        string text = currentLayer == 1 ? "1 OUTSIDE" : currentLayer + " DUNGEON " + (currentLayer - 1);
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

        bool shift = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
        bool wait = kb.sKey.wasPressedThisFrame || (!shift && kb.periodKey.wasPressedThisFrame);

        if (shift && kb.periodKey.wasPressedThisFrame && currentLayer >= 2 && playerY * mapWidth + playerX == hatchIndex)
        {
            EnterLayer(currentLayer + 1);
            return;
        }

        if (shift && kb.commaKey.wasPressedThisFrame && currentLayer >= 2 && playerY * mapWidth + playerX == stairIndex)
        {
            int prev = currentLayer - 1;
            int spawn = prev == 1 ? islandEntryIndex : dungeonHatches[prev - 2];
            EnterLayer(prev, spawn);
            return;
        }

        if (kb.aKey.wasPressedThisFrame)
        {
            autoExplore = !autoExplore;
            autoTimer = 0f;
            if (autoExplore)
            {
                autoEntrySeen = entryIndex >= 0 && visible[entryIndex];
                autoHatchSeen = hatchIndex >= 0 && visible[hatchIndex];
                autoStairSeen = stairIndex >= 0 && visible[stairIndex];
            }
        }

        if (kb.rKey.wasPressedThisFrame)
        {
            autoExplore = false;
            if (resting)
            {
                resting = false;
                AddLog("You stop resting.");
            }
            else if (health == null || health.Current >= health.Max)
            {
                AddLog("You are already at full health.");
            }
            else if (EnemyNear())
            {
                AddLog("You cannot rest with enemies nearby.");
            }
            else
            {
                resting = true;
                restTimer = 0f;
                AddLog("You rest.");
            }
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
        if (!shift && kb.commaKey.wasPressedThisFrame) { dx += 1; dy += 1; }

        int hx = 0;
        int hy = 0;
        if (kb.uKey.isPressed) { hx -= 1; hy -= 1; }
        else if (kb.oKey.isPressed) { hx += 1; hy -= 1; }
        else if (kb.mKey.isPressed) { hx -= 1; hy += 1; }
        else if (!shift && kb.commaKey.isPressed) { hx += 1; hy += 1; }
        else if (kb.iKey.isPressed) hy -= 1;
        else if (kb.kKey.isPressed) hy += 1;
        else if (kb.jKey.isPressed) hx -= 1;
        else if (kb.lKey.isPressed) hx += 1;

        if (hx != 0 || hy != 0)
        {
            if (hx != holdX || hy != holdY)
            {
                holdX = hx;
                holdY = hy;
                holdTime = 0f;
                holdRepeat = 0f;
            }
            holdTime += Time.deltaTime;
            if (holdTime >= holdDelay)
            {
                if (holdRepeat <= 0f)
                {
                    holdRepeat = holdInterval;
                    if (dx == 0 && dy == 0)
                    {
                        dx = hx;
                        dy = hy;
                    }
                }
                else
                {
                    holdRepeat -= Time.deltaTime;
                }
            }
        }
        else
        {
            holdX = 0;
            holdY = 0;
            holdTime = 0f;
            holdRepeat = 0f;
        }

        bool moved = false;
        bool acted = false;
        if (dx != 0 || dy != 0)
        {
            int nx = playerX + dx;
            int ny = playerY + dy;
            if (nx >= 0 && ny >= 0 && nx < mapWidth && ny < mapHeight)
            {
                int target = EnemyAt(ny * mapWidth + nx);
                if (target >= 0)
                {
                    PlayerAttack(enemies[target]);
                    acted = true;
                }
                else if (mapCells[ny * mapWidth + nx])
                {
                    playerX = nx;
                    playerY = ny;
                    if (entryIndex >= 0 && ny * mapWidth + nx == entryIndex)
                    {
                        EnterLayer(currentLayer + 1);
                        return;
                    }
                    moved = true;
                    acted = true;
                }
            }
        }

        if (dx != 0 || dy != 0 || wait) autoExplore = false;

        if (autoExplore)
        {
            autoTimer += Time.deltaTime;
            if (autoTimer >= autoStepDelay)
            {
                autoTimer = 0f;
                int next = AutoStep();
                if (next < 0 || EnemyAt(next) >= 0)
                {
                    autoExplore = false;
                }
                else
                {
                    playerX = next % mapWidth;
                    playerY = next / mapWidth;
                    moved = true;
                    acted = true;
                }
            }
        }

        if (dx != 0 || dy != 0 || wait) resting = false;
        if (wait)
        {
            acted = true;
            if (log.Count == 0 || log[log.Count - 1] != "You wait.") AddLog("You wait.");
        }

        if (resting && !acted)
        {
            restTimer += Time.deltaTime;
            if (restTimer >= restStep)
            {
                restTimer = 0f;
                acted = true;
            }
        }

        if (acted)
        {
            int healthBefore = health != null ? health.Current : 0;
            UpdateVisibility();
            if (autoExplore && FoundSpecial()) autoExplore = false;
            EnemyTurn();
            if (phase != Phase.Game) return;
            Regenerate();
            if (resting)
            {
                if (health.Current >= health.Max)
                {
                    resting = false;
                    AddLog("You are fully rested.");
                }
                else if (health.Current < healthBefore || EnemyNear())
                {
                    resting = false;
                    AddLog("You are interrupted.");
                }
            }
            if (autoExplore && EnemyNear()) autoExplore = false;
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

        if (moved || acted || logDirty)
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

    int AutoStep()
    {
        int total = mapWidth * mapHeight;
        int start = playerY * mapWidth + playerX;

        for (int i = 0; i < total; i++) autoPrev[i] = -2;
        int head = 0;
        int tail = 0;
        autoPrev[start] = -1;
        autoQueue[tail++] = start;

        int target = -1;
        while (head < tail)
        {
            int i = autoQueue[head++];
            if (i != start && !seen[i])
            {
                target = i;
                break;
            }

            int x = i % mapWidth;
            int y = i / mapWidth;
            if (x > 0) AutoVisit(i, i - 1, ref tail);
            if (x < mapWidth - 1) AutoVisit(i, i + 1, ref tail);
            if (y > 0) AutoVisit(i, i - mapWidth, ref tail);
            if (y < mapHeight - 1) AutoVisit(i, i + mapWidth, ref tail);
        }

        if (target < 0) return -1;

        int step = target;
        while (autoPrev[step] != start)
        {
            step = autoPrev[step];
            if (step < 0) return -1;
        }
        return step;
    }

    void AutoVisit(int from, int to, ref int tail)
    {
        if (autoPrev[to] != -2) return;
        if (!mapCells[to]) return;
        if (to == entryIndex || to == hatchIndex || to == stairIndex) return;
        autoPrev[to] = from;
        autoQueue[tail++] = to;
    }

    bool FoundSpecial()
    {
        if (!autoEntrySeen && entryIndex >= 0 && visible[entryIndex]) return true;
        if (!autoHatchSeen && hatchIndex >= 0 && visible[hatchIndex]) return true;
        if (!autoStairSeen && stairIndex >= 0 && visible[stairIndex]) return true;
        return false;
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

        for (int i = 0; i < total; i++)
        {
            byte mask = 0;
            if (visible[i] && EnemyAt(i) >= 0) mask = 1;
            if (mask == monsterDrawn[i]) continue;
            monsterDrawn[i] = mask;

            int x0;
            int y0;
            int x1;
            int y1;
            EnemyBounds(i, out x0, out y0, out x1, out y1);
            IncludeRect(ref dirtyX0, ref dirtyY0, ref dirtyX1, ref dirtyY1, x0, y0, x1, y1);
        }

        for (int i = 0; i < enemies.Count; i++)
        {
            Enemy e = enemies[i];
            if (e.Hp <= 0) continue;
            int ei = e.Y * mapWidth + e.X;
            if (!visible[ei]) continue;

            int x0;
            int y0;
            int x1;
            int y1;
            EnemyBounds(ei, out x0, out y0, out x1, out y1);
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

        for (int k = 0; k < enemies.Count; k++)
        {
            Enemy e = enemies[k];
            if (e.Hp <= 0) continue;
            int ei = e.Y * mapWidth + e.X;
            if (!visible[ei]) continue;

            ClearCellPx(ei);
            drawZ = e.Y * 100 + 40;
            drawAlpha = 1f;
            DrawGlyph(e.Glyph, cellPx[ei], cellPy[ei], Mathf.Max(1, cellSize[ei] - 1), enemyColor);
        }

        int tx;
        int ty;
        int ts;
        Project(playerX, playerY, out tx, out ty, out ts);
        ClearCellPx(playerY * mapWidth + playerX);
        drawZ = playerY * 100 + 50;
        drawAlpha = 1f;
        DrawGlyph('@', tx, ty, Mathf.Max(1, ts - 1), logoColor);
        logDirty = false;
        DrawHud();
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
        else if (i == hatchIndex || i == stairIndex)
        {
            int scale = Mathf.Max(1, size * 2 / 3);
            int gw = GlyphWidth * scale;
            int gh = GlyphHeight * scale;
            x0 = px - gw / 2 - 1;
            y0 = py - gh / 2 - 1;
            x1 = px + gw / 2 + 1;
            y1 = py + gh / 2 + 1;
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
        else if (i == hatchIndex)
        {
            ClearCellPx(i);
            DrawGlyph('>', px, py, Mathf.Max(1, size * 2 / 3), lit ? pathColor : fogColor);
        }
        else if (i == stairIndex)
        {
            ClearCellPx(i);
            DrawGlyph('<', px, py, Mathf.Max(1, size * 2 / 3), lit ? pathColor : fogColor);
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
        WriteRectPx(px - trunkW / 2, canopyBottom, trunkW, bottom - canopyBottom, trunk);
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

    static readonly EnemyKind[] Tier1 = { EnemyKind.Rat, EnemyKind.Rat, EnemyKind.Kobold, EnemyKind.Bat, EnemyKind.Goblin };
    static readonly EnemyKind[] Tier2 = { EnemyKind.Kobold, EnemyKind.Goblin, EnemyKind.Goblin, EnemyKind.Skeleton, EnemyKind.Gnoll };
    static readonly EnemyKind[] Tier3 = { EnemyKind.Goblin, EnemyKind.Gnoll, EnemyKind.Skeleton, EnemyKind.Imp, EnemyKind.Orc };
    static readonly EnemyKind[] Tier4 = { EnemyKind.Gnoll, EnemyKind.Imp, EnemyKind.Orc, EnemyKind.Orc, EnemyKind.Zombie, EnemyKind.Ogre };

    EnemyKind PickEnemyKind(int depth)
    {
        if (depth <= 1) return Tier1[Rand(Tier1.Length)];
        if (depth == 2) return Tier2[Rand(Tier2.Length)];
        if (depth == 3) return Tier3[Rand(Tier3.Length)];
        return Tier4[Rand(Tier4.Length)];
    }

    void SpawnEnemies()
    {
        enemies.Clear();
        int total = mapWidth * mapHeight;
        int count = currentLayer == 1 ? 0 : currentLayer;
        int placed = 0;
        int guard = 0;
        while (placed < count && guard < total * 8)
        {
            guard++;
            int i = Rand(total);
            if (!mapCells[i]) continue;
            if (HasProp(i)) continue;
            if (i == entryIndex || i == hatchIndex || i == stairIndex) continue;
            if (i == playerY * mapWidth + playerX) continue;
            if (EnemyAt(i) >= 0) continue;

            int dx = i % mapWidth - playerX;
            int dy = i / mapWidth - playerY;
            int d2 = dx * dx + dy * dy;
            if (d2 < 36) continue;

            EnemyKind kind = PickEnemyKind(currentLayer - 1);
            enemies.Add(Enemy.Create(kind, i % mapWidth, i / mapWidth));
            placed++;
        }
    }

    int EnemyAt(int cell)
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            Enemy e = enemies[i];
            if (e.Hp > 0 && e.Y * mapWidth + e.X == cell) return i;
        }
        return -1;
    }

    void EnemyTurn()
    {
        for (int k = enemies.Count - 1; k >= 0; k--)
        {
            Enemy e = enemies[k];
            if (e.Hp <= 0)
            {
                enemies.RemoveAt(k);
                continue;
            }

            if (e.Slow > 1)
            {
                e.SlowTick++;
                if (e.SlowTick % e.Slow != 0) continue;
            }

            bool adjacent = CanAttack(e);
            bool sees = CanSeePlayer(e) || HearsPlayer(e);

            if (e.State == EnemyState.Asleep && (sees || adjacent))
            {
                Wake(e);
                sees = true;
            }

            if (sees)
            {
                Alert(e);
            }
            else if (e.State == EnemyState.Asleep)
            {
                continue;
            }

            if (e.State == EnemyState.Fleeing && !sees)
            {
                e.Broken = true;
                e.State = EnemyState.Wandering;
                e.Cooldown = 1 + Rand(3);
            }

            if (e.State == EnemyState.Fleeing && e.FleeTime <= 0)
            {
                e.Broken = true;
                e.State = EnemyState.Hunting;
            }

            if (e.State == EnemyState.Fleeing)
            {
                e.FleeTime--;
                int step = FleeStep(e);
                if (step >= 0)
                {
                    MoveEnemy(e, step);
                    continue;
                }

                if (adjacent)
                {
                    EnemyStrike(e);
                    if (phase != Phase.Game) return;
                    continue;
                }

                e.State = EnemyState.Hunting;
            }

            if (adjacent)
            {
                EnemyStrike(e);
                if (phase != Phase.Game) return;
                continue;
            }

            if (e.State == EnemyState.Hunting)
            {
                if (!sees)
                {
                    e.Memory--;
                    if (e.Memory <= 0)
                    {
                        e.HasTarget = false;
                        e.State = EnemyState.Wandering;
                        e.Cooldown = 1 + Rand(3);
                        continue;
                    }
                }

                if (!e.HasTarget && !PickSearchTarget(e))
                {
                    e.State = EnemyState.Wandering;
                    e.Cooldown = 1 + Rand(3);
                    continue;
                }

                if (e.Erratic && Rand(4) == 0)
                {
                    int flit = WanderStep(e);
                    if (flit >= 0) MoveEnemy(e, flit);
                    continue;
                }

                int step = EnemyStep(e, e.TargetX, e.TargetY);
                if (step < 0)
                {
                    e.HasTarget = false;
                    continue;
                }

                MoveEnemy(e, step);

                if (CanSeePlayer(e) || HearsPlayer(e))
                {
                    Alert(e);
                }
                else if (e.X == e.TargetX && e.Y == e.TargetY)
                {
                    e.HasTarget = false;
                }
                continue;
            }

            if (e.Cooldown > 0)
            {
                e.Cooldown--;
                continue;
            }

            e.Cooldown = 1 + Rand(3);
            int wander = WanderStep(e);
            if (wander >= 0) MoveEnemy(e, wander);
        }
    }

    void EnemyStrike(Enemy e)
    {
        int dmg = EnemyAttack(e);
        if (phase != Phase.Game) return;
        if (dmg > 0) AddLog("The " + e.Name + " hits you for " + dmg + ".");
        else AddLog("The " + e.Name + " misses you.");
    }

    void Alert(Enemy e)
    {
        if (e.Hp <= 0) return;
        if (e.Hp <= e.FleeHp && !e.Broken)
        {
            if (e.State != EnemyState.Fleeing)
            {
                e.State = EnemyState.Fleeing;
                e.FleeTime = 3 + Rand(2);
            }
        }
        else
        {
            e.State = EnemyState.Hunting;
        }
        e.TargetX = playerX;
        e.TargetY = playerY;
        e.HasTarget = true;
        e.Memory = 8;
    }

    void Wake(Enemy e)
    {
        if (e.State != EnemyState.Asleep)
        {
            Alert(e);
            return;
        }

        Alert(e);
        if (visible[e.Y * mapWidth + e.X]) AddLog("The " + e.Name + " notices you.");
        WakePack(e);
    }

    void WakePack(Enemy e)
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            Enemy o = enemies[i];
            if (o == e || o.Hp <= 0 || o.State != EnemyState.Asleep) continue;
            int dx = o.X - e.X;
            int dy = o.Y - e.Y;
            if (dx * dx + dy * dy > 25) continue;
            Alert(o);
        }
    }

    void MoveEnemy(Enemy e, int cell)
    {
        e.X = cell % mapWidth;
        e.Y = cell / mapWidth;
    }

    int FleeStep(Enemy e)
    {
        int total = mapWidth * mapHeight;
        for (int i = 0; i < total; i++) enemyDist[i] = -1;

        int head = 0;
        int tail = 0;
        int start = playerY * mapWidth + playerX;
        enemyDist[start] = 0;
        enemyQueue[tail++] = start;

        while (head < tail)
        {
            int i = enemyQueue[head++];
            int x = i % mapWidth;
            int y = i / mapWidth;
            int nd = enemyDist[i] + 1;

            for (int d = 0; d < 8; d++)
            {
                int nx = x + DirX[d];
                int ny = y + DirY[d];
                if (nx < 0 || ny < 0 || nx >= mapWidth || ny >= mapHeight) continue;

                int n = ny * mapWidth + nx;
                if (enemyDist[n] >= 0) continue;
                if (!mapCells[n]) continue;
                if (DirX[d] != 0 && DirY[d] != 0 && (!mapCells[y * mapWidth + nx] || !mapCells[ny * mapWidth + x])) continue;

                enemyDist[n] = nd;
                enemyQueue[tail++] = n;
            }
        }

        int self = e.Y * mapWidth + e.X;
        int best = -1;
        int bestD = enemyDist[self];

        for (int d = 0; d < 8; d++)
        {
            int nx = e.X + DirX[d];
            int ny = e.Y + DirY[d];
            if (nx < 0 || ny < 0 || nx >= mapWidth || ny >= mapHeight) continue;

            int n = ny * mapWidth + nx;
            if (!mapCells[n]) continue;
            if (n == playerY * mapWidth + playerX) continue;
            if (EnemyAt(n) >= 0) continue;
            if (DirX[d] != 0 && DirY[d] != 0 && (!mapCells[e.Y * mapWidth + nx] || !mapCells[ny * mapWidth + e.X])) continue;

            int nd = enemyDist[n];
            if (nd < 0) continue;
            if (nd <= bestD) continue;

            bestD = nd;
            best = n;
        }

        return best;
    }

    int WanderStep(Enemy e)
    {
        int count = 0;

        for (int d = 0; d < 8; d++)
        {
            int nx = e.X + DirX[d];
            int ny = e.Y + DirY[d];
            if (nx < 0 || ny < 0 || nx >= mapWidth || ny >= mapHeight) continue;

            int n = ny * mapWidth + nx;
            if (!mapCells[n]) continue;
            if (n == playerY * mapWidth + playerX) continue;
            if (EnemyAt(n) >= 0) continue;
            if (DirX[d] != 0 && DirY[d] != 0 && (!mapCells[e.Y * mapWidth + nx] || !mapCells[ny * mapWidth + e.X])) continue;

            enemyQueue[count++] = n;
        }

        if (count == 0) return -1;

        int hx = e.X - e.HomeX;
        int hy = e.Y - e.HomeY;
        if (hx * hx + hy * hy <= 25) return enemyQueue[Rand(count)];

        int best = -1;
        int bestD = int.MaxValue;
        for (int i = 0; i < count; i++)
        {
            int n = enemyQueue[i];
            int dx = n % mapWidth - e.HomeX;
            int dy = n / mapWidth - e.HomeY;
            int d2 = dx * dx + dy * dy;
            if (d2 >= bestD) continue;
            bestD = d2;
            best = n;
        }
        return best;
    }

    int EnemyAttack(Enemy e)
    {
        if (!HitRoll(e.Accuracy, PlayerEvasion)) return 0;

        int dmg = DamageRoll(e.DamageSides, e.DamageBonus, PlayerArmour);
        health.TakeDamage(dmg);
        regenCounter = 0;
        if (health.Current <= 0)
        {
            PlayerDie();
            return dmg;
        }
        return dmg;
    }

    void PlayerAttack(Enemy e)
    {
        if (!HitRoll(PlayerAccuracy, e.Evasion))
        {
            AddLog("You miss the " + e.Name + ".");
            Alert(e);
            WakePack(e);
            return;
        }

        int dmg = DamageRoll(PlayerDamageSides, 0, e.Armour);
        e.Hp -= dmg;
        if (e.Hp <= 0)
        {
            e.Hp = 0;
            AddLog("You kill the " + e.Name + ".");
            WakePack(e);
            return;
        }

        AddLog("You hit the " + e.Name + " for " + dmg + ".");
        Alert(e);
        WakePack(e);
    }

    bool HitRoll(int accuracy, int evasion)
    {
        int atk = Rand(accuracy * 2 + 1);
        int def = Rand(evasion * 2 + 1);
        return atk > def;
    }

    int DamageRoll(int sides, int bonus, int armour)
    {
        return Mathf.Max(1, Rand(sides) + 1 + bonus - armour);
    }

    bool CanSeePlayer(Enemy e)
    {
        int dx = playerX - e.X;
        int dy = playerY - e.Y;
        int range = e.State == EnemyState.Asleep ? e.NoticeRange : e.Sight;
        if (dx * dx + dy * dy > range * range) return false;
        return HasLineOfSight(e.X, e.Y, playerX, playerY);
    }

    bool HearsPlayer(Enemy e)
    {
        return Mathf.Abs(playerX - e.X) <= 2 && Mathf.Abs(playerY - e.Y) <= 2;
    }

    bool CanAttack(Enemy e)
    {
        if (Mathf.Abs(playerX - e.X) > 1 || Mathf.Abs(playerY - e.Y) > 1) return false;
        return HasLineOfSight(e.X, e.Y, playerX, playerY);
    }

    bool PickSearchTarget(Enemy e)
    {
        for (int tries = 0; tries < 32; tries++)
        {
            int x = e.X + Rand(9) - 4;
            int y = e.Y + Rand(9) - 4;
            if (!IsFloor(x, y)) continue;
            if (x == e.X && y == e.Y) continue;
            if (x == playerX && y == playerY) continue;
            if (EnemyAt(y * mapWidth + x) >= 0) continue;

            e.TargetX = x;
            e.TargetY = y;
            e.HasTarget = true;
            return true;
        }
        return false;
    }

    int EnemyStep(Enemy e, int gx, int gy)
    {
        int total = mapWidth * mapHeight;
        int start = e.Y * mapWidth + e.X;
        int goal = gy * mapWidth + gx;
        if (goal < 0 || goal >= total) return -1;
        if (goal == start) return -1;
        if (!mapCells[goal]) return -1;
        for (int i = 0; i < total; i++) enemyPrev[i] = -2;

        int head = 0;
        int tail = 0;
        enemyPrev[start] = -1;
        enemyQueue[tail++] = start;

        while (head < tail && enemyPrev[goal] == -2)
        {
            int i = enemyQueue[head++];
            int x = i % mapWidth;
            int y = i / mapWidth;

            for (int d = 0; d < 8; d++)
            {
                int nx = x + DirX[d];
                int ny = y + DirY[d];
                if (nx < 0 || ny < 0 || nx >= mapWidth || ny >= mapHeight) continue;

                int n = ny * mapWidth + nx;
                if (enemyPrev[n] != -2) continue;
                if (!mapCells[n]) continue;
                if (n != goal && EnemyAt(n) >= 0) continue;
                if (DirX[d] != 0 && DirY[d] != 0 && (!mapCells[y * mapWidth + nx] || !mapCells[ny * mapWidth + x])) continue;

                enemyPrev[n] = i;
                enemyQueue[tail++] = n;
            }
        }

        if (enemyPrev[goal] == -2) return -1;

        int cur = goal;
        int step = -1;
        while (cur != start)
        {
            step = cur;
            cur = enemyPrev[cur];
            if (cur < 0) return -1;
        }
        return step;
    }

    bool EnemyNear()
    {
        int r = viewRadius + 2;
        for (int i = 0; i < enemies.Count; i++)
        {
            Enemy e = enemies[i];
            if (e.Hp <= 0) continue;
            int dx = e.X - playerX;
            int dy = e.Y - playerY;
            if (dx * dx + dy * dy > r * r) continue;
            if (visible[e.Y * mapWidth + e.X]) return true;
        }
        return false;
    }

    void Regenerate()
    {
        if (health == null || health.Current >= health.Max)
        {
            regenCounter = 0;
            return;
        }

        regenCounter++;
        if (regenCounter < RegenTurns) return;
        regenCounter = 0;
        health.Heal(1);
        if (!resting) AddLog("You feel better.");
    }

    void PlayerDie()
    {
        autoExplore = false;
        resting = false;
        holdX = 0;
        holdY = 0;
        holdTime = 0f;
        holdRepeat = 0f;
        AddLog("You die.");
        phase = Phase.Dead;
        ShowDeath();
    }

    void ShowDeath()
    {
        Clear();
        int y = CenterY();
        DrawText("YOU DIED", CenterX("YOU DIED"), y, logoColor, true);
        DrawText("PRESS ANY KEY", CenterX("PRESS ANY KEY"), y + GlyphHeight + 4, menuColor, false);
        Simulate();
        Render();
    }

    void UpdateDead()
    {
        Keyboard kb = Keyboard.current;
        if (!kb.anyKey.wasPressedThisFrame) return;
        if (health != null) health.Heal(health.Max);
        QuitToMenu();
    }

    void AddLog(string s)
    {
        if (string.IsNullOrEmpty(s)) return;
        log.Add(s);
        if (log.Count > 8) log.RemoveAt(0);
        logDirty = true;
    }

    void EnemyBounds(int i, out int x0, out int y0, out int x1, out int y1)
    {
        int px = cellPx[i];
        int py = cellPy[i];
        int scale = Mathf.Max(1, cellSize[i] - 1);
        int gx0 = px - GlyphWidth * scale / 2;
        int gy0 = py - GlyphHeight * scale / 2;
        x0 = gx0 - scale;
        y0 = gy0 - scale;
        x1 = gx0 + GlyphWidth * scale + scale;
        y1 = gy0 + GlyphHeight * scale + scale;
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
        int viewH = height - HudHeight();
        float pxPerCell = (float)width / mapWidth * 0.9f;
        float pyPerCell = (float)viewH / mapHeight * floorStretch;
        spanX = Mathf.Max(2, Mathf.RoundToInt(pxPerCell * scale * zoom));
        spanY = Mathf.Max(2, Mathf.RoundToInt(pyPerCell * scale * zoom));
    }

    void Project(int wx, int wy, out int px, out int py, out int size)
    {
        int viewH = height - HudHeight();
        float focusX = Mathf.Lerp(mapWidth * 0.5f, playerX + 0.5f, camT);
        float focusY = Mathf.Lerp(mapHeight * 0.5f, playerY + 0.5f, camT);
        float zoom = Mathf.Lerp(1f, cameraZoom, camT);
        float tx = wx + 0.5f - focusX;
        float ty = (wy + 0.5f - focusY) / mapHeight;
        float scale = Mathf.Lerp(farScale, nearScale, (wy + 0.5f) / mapHeight);
        float pxPerCell = (float)width / mapWidth * 0.9f;

        px = Mathf.RoundToInt(width * 0.5f + tx * pxPerCell * scale * zoom);
        py = Mathf.RoundToInt(viewH * 0.5f + ty * viewH * (floorStretch * scale * zoom + cameraPitch * camT));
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

    public void TakeDamage(int amount)
    {
        health.TakeDamage(amount);
        RedrawGame();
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

        if (phase == Phase.Game) DrawHud();
        if (apply) pendingUpload = true;
    }

    void DrawHud()
    {
        if (health == null) return;
        int hudH = HudHeight();
        int top = height - hudH;
        int scale = Mathf.Max(1, cell / 2);
        int border = scale;
        int textH = GlyphHeight * scale;
        int lineH = textH + Mathf.Max(2, scale);
        int headerY = top + border + 4;
        int logY = headerY + lineH;
        int x = border + 6;
        int lines = Mathf.Min(3, log.Count);

        drawAlpha = 1f;
        drawZ = int.MaxValue;

        WriteRectPx(0, top, width, hudH, hudColor);

        Color32 frame = Color.white;
        WriteRectPx(0, top, width, border, frame);
        WriteRectPx(0, height - border, width, border, frame);
        WriteRectPx(0, top, border, hudH, frame);
        WriteRectPx(width - border, top, border, hudH, frame);

        string text = "HP " + health.Current;
        DrawHudText(text, x + 1, headerY + 1, scale, hudShadowColor);
        DrawHudText(text, x, headerY, scale, hudTextColor);

        string level = currentLayer == 1 ? "OUTSIDE" : "LEVEL " + (currentLayer - 1);
        int levelW = level.Length * (GlyphWidth + 1) * scale - scale;
        int lx = width - border - 6 - levelW;
        DrawHudText(level, lx + 1, headerY + 1, scale, hudShadowColor);
        DrawHudText(level, lx, headerY, scale, hudTextColor);

        for (int i = 0; i < lines; i++)
        {
            string line = log[log.Count - lines + i];
            int ly = logY + i * lineH;
            DrawHudText(line, x + 1, ly + 1, scale, hudShadowColor);
            DrawHudText(line, x, ly, scale, hudTextColor);
        }
    }

    int HudHeight()
    {
        int hudRows = Mathf.Max(18, rows / 10);
        return hudRows * cell;
    }

    void DrawHudText(string s, int x, int y, int scale, Color32 color)
    {
        for (int i = 0; i < s.Length; i++)
        {
            int glyph = FindGlyph(char.ToUpperInvariant(s[i]));
            if (glyph < 0) continue;

            string glyphRows = Font[glyph];
            int gx0 = x + i * (GlyphWidth + 1) * scale;
            for (int gy = 0; gy < GlyphHeight; gy++)
            {
                for (int gx = 0; gx < GlyphWidth; gx++)
                {
                    if (glyphRows[2 + gy * RowStride + gx] != '#') continue;
                    WriteRectPx(gx0 + gx * scale, y + gy * scale, scale, scale, color);
                }
            }
        }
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
