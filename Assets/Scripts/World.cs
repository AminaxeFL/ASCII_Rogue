using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class World : MonoBehaviour
{
    enum Phase { Intro, Menu, Game, Pause, Dead, End }

    class Item
    {
        public string Name;
        public string Short;
        public char Glyph;
        public Color32 Color;
        public int Slot;
        public int Armour;
        public int Damage;
        public int Accuracy;
        public int Heal;
        public int Tier;
        public bool Weapon;
        public bool Potion;
    }

    class SaveData
    {
        public uint Seed = 1;
        public int PlayerX;
        public int PlayerY;
        public int MapWidth;
        public int MapHeight;
        public int CurrentLayer;
        public int EntryIndex;
        public int HatchIndex;
        public int StairIndex;
        public int IslandEntryIndex;
        public int MinotaurShiftCounter;
        public int RegenCounter;
        public bool CameraFocus;
        public float CamT;
        public float CamVel;
        public float Timer;
        public int HealthCurrent;
        public int HealthBonus;
        public List<string> Log = new List<string>();
        public int IslandWidth;
        public int IslandHeight;
        public int IslandEntryX;
        public int IslandEntryY;
        public int IslandStartX;
        public int IslandStartY;
        public bool[] IslandCells;
        public byte[] IslandProps;
        public bool[] IslandPath;
        public List<bool[]> Maps = new List<bool[]>();
        public List<int> Hatches = new List<int>();
        public List<int> Stairs = new List<int>();
        public List<byte[]> Chests = new List<byte[]>();
        public List<Item> Inventory = new List<Item>();
        public Item[] Equipped = new Item[EquipSlots];
        public List<Dictionary<int, List<Item>>> Floor = new List<Dictionary<int, List<Item>>>();
        public List<Enemy> Enemies = new List<Enemy>();
        public bool[] Seen;
    }

    class SaveEntry
    {
        public string Path;
        public string Name;
        public int Layer;
        public long Ticks;
    }

    const int SlotHead = 0;
    const int SlotNeck = 1;
    const int SlotChest = 2;
    const int SlotTorso = 3;
    const int SlotArmL = 4;
    const int SlotArmR = 5;
    const int SlotHandL = 6;
    const int SlotHandR = 7;
    const int SlotLegL = 8;
    const int SlotLegR = 9;
    const int SlotFootL = 10;
    const int SlotFootR = 11;
    const int BodySlots = 12;
    const int SlotWeapon = 12;
    const int SlotShield = 13;
    const int SlotRing = 14;
    const int SlotCloak = 15;
    const int EquipSlots = 16;
    const int InventorySlots = 25;
    const int CaveFirstLevel = 10;
    const int CaveLastLevel = 19;
    const int MinotaurLevel = 20;
    const int MinotaurLayer = MinotaurLevel + 1;
    const int WallShiftTurns = 4;

    static readonly string[] SlotNames = { "HEAD", "NECK", "CHEST", "TORSO", "ARM L", "ARM R", "HAND L", "HAND R", "LEG L", "LEG R", "FOOT L", "FOOT R", "WEAPON", "SHIELD", "RING", "CLOAK" };
    static readonly float[] BodyCol = { 0f, 0f, 0f, 0f, -1f, 1f, -1f, 1f, -0.5f, 0.5f, -0.5f, 0.5f, -2f, -2f, 2f, 2f };
    static readonly int[] BodyRow = { 0, 1, 2, 3, 2, 2, 3, 3, 4, 4, 5, 5, 2, 3, 2, 3 };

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
    [SerializeField] Color chestColor = new Color(0.9f, 0.66f, 0.2f, 1f);
    [SerializeField] Color lootArmourColor = new Color(0.82f, 0.84f, 0.9f, 1f);
    [SerializeField] Color lootWeaponColor = new Color(0.9f, 0.86f, 0.7f, 1f);
    [SerializeField] Color lootPotionColor = new Color(0.55f, 0.85f, 0.55f, 1f);
    [SerializeField] Color panelFrameColor = Color.white;
    [SerializeField] Color selectionColor = new Color(0.17f, 0.15f, 0.08f, 1f);
    [SerializeField] Color dividerColor = new Color(0.32f, 0.34f, 0.4f, 1f);
    [SerializeField] Color slotLabelColor = new Color(0.28f, 0.29f, 0.33f, 1f);
    [SerializeField] Color disabledColor = new Color(0.24f, 0.24f, 0.26f, 1f);

    const int GlyphWidth = 5;
    const int GlyphHeight = 7;
    const int Advance = 6;
    const int RowStride = 6;
    const string Title = "Dark Vale";
    const string PauseTitle = "PAUSED";
    static readonly string[] MenuItems = { "NEW GAME", "SAVE GAME", "LOAD GAME", "EXIT" };
    static readonly string[] PauseItems = { "CONTINUE", "SAVE GAME", "LOAD GAME", "QUIT" };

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
        "< ...#./..#../.#.../#..../.#.../..#../...#.",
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
    bool gameActive;
    string menuMessage = "";
    bool savesMenuActive;
    bool nameEntryActive;
    bool nameEntryNew;
    bool nameEntryFromSaves;
    string nameInput = "";
    int savesIndex;
    int deleteConfirmIndex = -1;
    List<SaveEntry> saveEntries = new List<SaveEntry>();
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
    int minotaurShiftCounter;
    bool mapChanged;
    int[] shiftSeen;
    int[] shiftQueue;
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
    byte[] mapChests;
    List<byte[]> dungeonChests = new List<byte[]>();
    List<Item> inventory = new List<Item>();
    List<Dictionary<int, List<Item>>> floorItems = new List<Dictionary<int, List<Item>>>();
    Item[] equipped = new Item[EquipSlots];
    List<Item> lootTable = new List<Item>();
    bool lootPanelActive;
    int lootPanelCell = -1;
    List<string> lootLines = new List<string>();
    List<Color32> lootColors = new List<Color32>();
    bool inventoryActive;
    int inventorySelected;
    int inventoryPane;
    int bodySelected;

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
        else if (phase == Phase.Dead || phase == Phase.End)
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

    bool HasSaves()
    {
        try
        {
            string dir = SaveDirectory();
            if (!Directory.Exists(dir)) return false;
            string[] files = Directory.GetFiles(dir, "*.txt");
            for (int i = 0; i < files.Length; i++)
            {
                try
                {
                    using (StreamReader reader = new StreamReader(files[i]))
                    {
                        string first = reader.ReadLine();
                        if (first != null && first.Trim() == "DARKVALE_SAVE|1") return true;
                    }
                }
                catch { }
            }
        }
        catch { }
        return false;
    }

    bool IsMenuItemEnabled(int i)
    {
        if (i == 1) return gameActive;
        if (i == 2) return HasSaves();
        return true;
    }

    bool IsPauseItemEnabled(int i)
    {
        if (i == 1) return gameActive;
        if (i == 2) return HasSaves();
        return true;
    }

    int StepMenuItem(int current, int dir, bool menu)
    {
        int count = menu ? MenuItems.Length : PauseItems.Length;
        for (int k = 0; k < count; k++)
        {
            current = (current + dir + count) % count;
            bool enabled = menu ? IsMenuItemEnabled(current) : IsPauseItemEnabled(current);
            if (enabled) return current;
        }
        return 0;
    }

    void UpdateMenu()
    {
        Keyboard kb = Keyboard.current;
        if (nameEntryActive)
        {
            UpdateNameEntry();
            return;
        }
        if (savesMenuActive)
        {
            UpdateSavesMenu();
            return;
        }
        if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
        {
            menuIndex = StepMenuItem(menuIndex, -1, true);
            menuMessage = "";
            RefreshMenu();
        }
        else if (kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame)
        {
            menuIndex = StepMenuItem(menuIndex, 1, true);
            menuMessage = "";
            RefreshMenu();
        }
        else if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)
        {
            if (!IsMenuItemEnabled(menuIndex))
            {
                menuMessage = menuIndex == 1 ? "NO GAME TO SAVE" : "NO SAVE FOUND";
                RefreshMenu();
                return;
            }
            if (menuIndex == 0)
            {
                menuMessage = "";
                StartGame();
            }
            else if (menuIndex == 1)
            {
                BeginNameEntry(true, false);
            }
            else if (menuIndex == 2)
            {
                OpenSavesMenu();
            }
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
        menuMessage = "";
        savesMenuActive = false;
        nameEntryActive = false;
        deleteConfirmIndex = -1;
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
        if (!IsPauseItemEnabled(pauseIndex)) pauseIndex = 0;
        Clear();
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
            bool enabled = IsPauseItemEnabled(i);
            Color32 color = !enabled ? disabledColor : selected ? logoColor : menuColor;
            DrawText(PauseItems[i], CenterX(PauseItems[i]), top + step * i, color, selected && enabled);
        }
        if (!string.IsNullOrEmpty(menuMessage))
        {
            int msgY = Mathf.Min(top + step * PauseItems.Length + 1, rows - GlyphHeight - 1);
            DrawText(menuMessage, CenterX(menuMessage), msgY, menuColor, false);
        }
    }

    void UpdatePause()
    {
        Keyboard kb = Keyboard.current;
        if (nameEntryActive)
        {
            UpdateNameEntry();
            return;
        }
        if (savesMenuActive)
        {
            UpdateSavesMenu();
            return;
        }
        if (kb.pKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame)
        {
            ResumeGame();
            return;
        }

        if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
        {
            pauseIndex = StepMenuItem(pauseIndex, -1, false);
            menuMessage = "";
            RefreshPause();
        }
        else if (kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame)
        {
            pauseIndex = StepMenuItem(pauseIndex, 1, false);
            menuMessage = "";
            RefreshPause();
        }
        else if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)
        {
            if (!IsPauseItemEnabled(pauseIndex))
            {
                menuMessage = pauseIndex == 1 ? "NO GAME TO SAVE" : "NO SAVE FOUND";
                RefreshPause();
                return;
            }
            if (pauseIndex == 0) ResumeGame();
            else if (pauseIndex == 1) BeginNameEntry(true, false);
            else if (pauseIndex == 2) OpenSavesMenu();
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
        menuMessage = "";
        savesMenuActive = false;
        nameEntryActive = false;
        deleteConfirmIndex = -1;
        ShowMenu();
    }

    void ResumeGame()
    {
        menuMessage = "";
        savesMenuActive = false;
        nameEntryActive = false;
        deleteConfirmIndex = -1;
        phase = Phase.Game;
        RedrawGame();
        if (bannerActive) DrawLayerBanner();
    }

    void RefreshSub()
    {
        Clear();
        if (nameEntryActive) DrawNameEntryText();
        else if (savesMenuActive) DrawSavesMenuText();
        else if (phase == Phase.Pause) DrawPauseText();
        else DrawMenuText();
        Simulate();
        Render();
    }

    void OpenSavesMenu()
    {
        RefreshSaveEntries();
        savesMenuActive = true;
        nameEntryActive = false;
        deleteConfirmIndex = -1;
        menuMessage = "";
        savesIndex = 0;
        RefreshSub();
    }

    void CloseSavesMenu()
    {
        savesMenuActive = false;
        nameEntryActive = false;
        deleteConfirmIndex = -1;
        menuMessage = "";
        if (phase == Phase.Pause) RefreshPause();
        else RefreshMenu();
    }

    void DrawSavesMenuText()
    {
        int titleY = rows / 8;
        int listTop = Mathf.RoundToInt(rows * 0.30f);
        int step = 9;
        int hintY = rows - 20;
        int messageY = hintY - 11;
        int listBottom = hintY - 22;

        DrawText("SAVES", CenterX("SAVES"), titleY, logoColor, true);

        int visibleRows = Mathf.Max(1, (listBottom - listTop) / step + 1);
        int start = 0;
        if (savesIndex >= visibleRows) start = savesIndex - visibleRows + 1;
        if (start > saveEntries.Count - visibleRows) start = Mathf.Max(0, saveEntries.Count - visibleRows);

        if (saveEntries.Count == 0)
        {
            DrawText("NO SAVES", CenterX("NO SAVES"), listTop, disabledColor, false);
        }
        else
        {
            int listX = Mathf.Max(2, cols / 2 - 80);
            int infoX = listX + 104;
            for (int k = 0; k < visibleRows; k++)
            {
                int i = start + k;
                if (i >= saveEntries.Count) break;
                bool sel = i == savesIndex;
                SaveEntry e = saveEntries[i];
                int y = listTop + k * step;
                Color32 color = sel ? logoColor : menuColor;
                string label = (sel ? "> " : "  ") + e.Name;
                DrawText(label, listX, y, color, sel);
                string info = e.Layer == 1 ? "OUTSIDE" : "LEVEL " + (e.Layer - 1);
                DrawText(info, infoX, y, sel ? logoColor : slotLabelColor, false);
            }
        }

        string line1 = "ENTER LOAD  N NEW SAVE  R RENAME";
        int x1 = CenterX(line1);
        DrawText("ENTER LOAD  ", x1, hintY, menuColor, false);
        DrawText("N NEW SAVE", x1 + 12 * Advance, hintY, gameActive ? menuColor : disabledColor, false);
        DrawText("  R RENAME", x1 + 22 * Advance, hintY, saveEntries.Count > 0 ? menuColor : disabledColor, false);

        string line2 = "D DELETE   ESC BACK";
        int x2 = CenterX(line2);
        bool hasEntries = saveEntries.Count > 0;
        DrawText("D DELETE", x2, hintY + 9, hasEntries ? menuColor : disabledColor, false);
        DrawText("   ESC BACK", x2 + 8 * Advance, hintY + 9, menuColor, false);

        if (!string.IsNullOrEmpty(menuMessage))
        {
            DrawText(menuMessage, CenterX(menuMessage), messageY, menuColor, false);
        }
    }

    void UpdateSavesMenu()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.escapeKey.wasPressedThisFrame)
        {
            CloseSavesMenu();
            return;
        }

        int count = saveEntries.Count;
        if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
        {
            if (count > 0) savesIndex = (savesIndex + count - 1) % count;
            deleteConfirmIndex = -1;
            menuMessage = "";
            RefreshSub();
        }
        else if (kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame)
        {
            if (count > 0) savesIndex = (savesIndex + 1) % count;
            deleteConfirmIndex = -1;
            menuMessage = "";
            RefreshSub();
        }
        else if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)
        {
            deleteConfirmIndex = -1;
            if (count == 0)
            {
                menuMessage = "NO SAVE FOUND";
                RefreshSub();
            }
            else if (LoadSavePath(saveEntries[savesIndex].Path))
            {
                return;
            }
            else
            {
                RefreshSub();
            }
        }
        else if (kb.nKey.wasPressedThisFrame)
        {
            deleteConfirmIndex = -1;
            if (!gameActive)
            {
                menuMessage = "NO GAME TO SAVE";
                RefreshSub();
            }
            else
            {
                BeginNameEntry(true, true);
            }
        }
        else if (kb.rKey.wasPressedThisFrame)
        {
            deleteConfirmIndex = -1;
            if (count == 0)
            {
                menuMessage = "NO SAVE FOUND";
                RefreshSub();
            }
            else
            {
                BeginNameEntry(false, true);
            }
        }
        else if (kb.dKey.wasPressedThisFrame || kb.deleteKey.wasPressedThisFrame)
        {
            if (count == 0)
            {
                menuMessage = "NO SAVE FOUND";
                RefreshSub();
            }
            else if (deleteConfirmIndex == savesIndex)
            {
                DeleteSelectedSave();
            }
            else
            {
                deleteConfirmIndex = savesIndex;
                menuMessage = "PRESS D AGAIN TO DELETE";
                RefreshSub();
            }
        }
    }

    void BeginNameEntry(bool isNew, bool fromSaves)
    {
        if (!isNew && (savesIndex < 0 || savesIndex >= saveEntries.Count)) return;
        nameEntryActive = true;
        nameEntryNew = isNew;
        nameEntryFromSaves = fromSaves;
        deleteConfirmIndex = -1;
        menuMessage = "";
        if (isNew)
        {
            RefreshSaveEntries();
            nameInput = DefaultSaveName();
        }
        else
        {
            nameInput = saveEntries[savesIndex].Name;
        }
        RefreshSub();
    }

    string DefaultSaveName()
    {
        for (int n = 1; n < 1000; n++)
        {
            string candidate = "SAVE " + n;
            bool used = false;
            for (int i = 0; i < saveEntries.Count; i++)
            {
                if (string.Equals(saveEntries[i].Name, candidate, System.StringComparison.OrdinalIgnoreCase))
                {
                    used = true;
                    break;
                }
            }
            if (used) continue;
            if (!File.Exists(SavePathForName(candidate))) return candidate;
        }
        return "SAVE";
    }

    void DrawNameEntryText()
    {
        string title = nameEntryNew ? "SAVE NAME" : "RENAME SAVE";
        DrawText(title, CenterX(title), rows / 5, logoColor, true);
        string shown = "> " + nameInput + " <";
        DrawText(shown, CenterX(shown), Mathf.RoundToInt(rows * 0.42f), logoColor, false);
        int hintY = rows - 26;
        DrawText("ENTER CONFIRM   ESC CANCEL", CenterX("ENTER CONFIRM   ESC CANCEL"), hintY, menuColor, false);
        DrawText("BACKSPACE DELETE", CenterX("BACKSPACE DELETE"), hintY + 9, menuColor, false);
        if (!string.IsNullOrEmpty(menuMessage))
        {
            DrawText(menuMessage, CenterX(menuMessage), Mathf.RoundToInt(rows * 0.56f), menuColor, false);
        }
    }

    void UpdateNameEntry()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.escapeKey.wasPressedThisFrame)
        {
            nameEntryActive = false;
            menuMessage = "";
            if (savesMenuActive) RefreshSub();
            else if (phase == Phase.Pause) RefreshPause();
            else RefreshMenu();
            return;
        }
        if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)
        {
            ConfirmNameEntry();
            return;
        }

        bool changed = false;
        if (kb.backspaceKey.wasPressedThisFrame && nameInput.Length > 0)
        {
            nameInput = nameInput.Substring(0, nameInput.Length - 1);
            changed = true;
        }

        foreach (var key in kb.allKeys)
        {
            if (!key.wasPressedThisFrame) continue;
            Key code = key.keyCode;
            char ch = '\0';
            if (code >= Key.A && code <= Key.Z) ch = (char)('A' + (code - Key.A));
            else if (code >= Key.Digit1 && code <= Key.Digit9) ch = (char)('1' + (code - Key.Digit1));
            else if (code == Key.Digit0) ch = '0';
            else if (code == Key.Space) ch = ' ';
            else if (code == Key.Minus) ch = '-';
            if (ch == '\0') continue;
            if (nameInput.Length >= 14) continue;
            nameInput += ch;
            changed = true;
        }

        if (changed)
        {
            menuMessage = "";
            RefreshSub();
        }
    }

    void ConfirmNameEntry()
    {
        string name = NormalizeName(nameInput);
        if (name.Length == 0)
        {
            menuMessage = "NAME IS EMPTY";
            RefreshSub();
            return;
        }

        if (nameEntryNew)
        {
            if (!gameActive)
            {
                menuMessage = "NO GAME TO SAVE";
                RefreshSub();
                return;
            }
            string path = SavePathForName(name);
            if (!SaveGameTo(name, path))
            {
                RefreshSub();
                return;
            }
            nameEntryActive = false;
            if (nameEntryFromSaves)
            {
                RefreshSaveEntries();
                savesIndex = 0;
                string full = Path.GetFullPath(path);
                for (int i = 0; i < saveEntries.Count; i++)
                {
                    if (string.Equals(Path.GetFullPath(saveEntries[i].Path), full, System.StringComparison.OrdinalIgnoreCase))
                    {
                        savesIndex = i;
                        break;
                    }
                }
                menuMessage = "GAME SAVED";
                RefreshSub();
            }
            else
            {
                savesMenuActive = false;
                if (phase == Phase.Pause) RefreshPause();
                else RefreshMenu();
            }
        }
        else
        {
            if (savesIndex < 0 || savesIndex >= saveEntries.Count)
            {
                nameEntryActive = false;
                RefreshSub();
                return;
            }
            SaveEntry entry = saveEntries[savesIndex];
            string newPath = SavePathForName(name);
            bool sameFile = string.Equals(Path.GetFullPath(newPath), Path.GetFullPath(entry.Path), System.StringComparison.OrdinalIgnoreCase);
            if (!sameFile && File.Exists(newPath))
            {
                menuMessage = "NAME IN USE";
                RefreshSub();
                return;
            }
            try
            {
                string[] lines = File.ReadAllLines(entry.Path, Encoding.UTF8);
                List<string> outLines = new List<string>();
                bool replaced = false;
                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].StartsWith("name|"))
                    {
                        outLines.Add("name|" + name);
                        replaced = true;
                    }
                    else outLines.Add(lines[i]);
                }
                if (!replaced) outLines.Insert(1, "name|" + name);
                File.WriteAllText(newPath, string.Join("\n", outLines.ToArray()) + "\n", new UTF8Encoding(false));
                if (!sameFile) File.Delete(entry.Path);
                nameEntryActive = false;
                RefreshSaveEntries();
                if (savesIndex >= saveEntries.Count) savesIndex = Mathf.Max(0, saveEntries.Count - 1);
                string full = Path.GetFullPath(newPath);
                for (int i = 0; i < saveEntries.Count; i++)
                {
                    if (string.Equals(Path.GetFullPath(saveEntries[i].Path), full, System.StringComparison.OrdinalIgnoreCase))
                    {
                        savesIndex = i;
                        break;
                    }
                }
                menuMessage = "SAVE RENAMED";
                RefreshSub();
            }
            catch
            {
                menuMessage = "RENAME FAILED";
                RefreshSub();
            }
        }
    }

    void DeleteSelectedSave()
    {
        if (savesIndex < 0 || savesIndex >= saveEntries.Count) return;
        try
        {
            File.Delete(saveEntries[savesIndex].Path);
            deleteConfirmIndex = -1;
            RefreshSaveEntries();
            if (savesIndex >= saveEntries.Count) savesIndex = Mathf.Max(0, saveEntries.Count - 1);
            menuMessage = "SAVE DELETED";
            RefreshSub();
        }
        catch
        {
            deleteConfirmIndex = -1;
            menuMessage = "DELETE FAILED";
            RefreshSub();
        }
    }

    void RefreshSaveEntries()
    {
        saveEntries.Clear();
        try
        {
            string dir = SaveDirectory();
            if (!Directory.Exists(dir)) return;
            string[] files = Directory.GetFiles(dir, "*.txt");
            for (int i = 0; i < files.Length; i++)
            {
                SaveEntry entry = ReadSaveEntry(files[i]);
                if (entry != null) saveEntries.Add(entry);
            }
            saveEntries.Sort(delegate (SaveEntry a, SaveEntry b) { return b.Ticks.CompareTo(a.Ticks); });
        }
        catch
        {
            saveEntries.Clear();
        }
    }

    SaveEntry ReadSaveEntry(string path)
    {
        try
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            if (lines.Length == 0 || lines[0].Trim() != "DARKVALE_SAVE|1") return null;
            string name = "";
            int layer = 1;
            for (int i = 1; i < lines.Length && i < 16; i++)
            {
                string line = lines[i];
                if (line.StartsWith("name|")) name = line.Substring(5);
                else if (line.StartsWith("layer|")) int.TryParse(line.Substring(6), NumberStyles.Integer, CultureInfo.InvariantCulture, out layer);
                else if (line == "end") break;
            }
            if (string.IsNullOrEmpty(name)) name = Path.GetFileNameWithoutExtension(path).Replace('_', ' ');
            name = NormalizeName(name);
            if (name.Length > 14) name = name.Substring(0, 14).Trim();
            if (name.Length == 0) name = "SAVE";
            SaveEntry entry = new SaveEntry();
            entry.Path = path;
            entry.Name = name;
            entry.Layer = layer;
            entry.Ticks = File.GetLastWriteTimeUtc(path).Ticks;
            return entry;
        }
        catch
        {
            return null;
        }
    }

    static string NormalizeName(string s)
    {
        if (s == null) return "";
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < s.Length; i++)
        {
            char c = char.ToUpperInvariant(s[i]);
            if ((c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == ' ' || c == '-') sb.Append(c);
            else if (c == '_') sb.Append(' ');
        }
        string r = sb.ToString().Trim();
        while (r.IndexOf("  ", System.StringComparison.Ordinal) >= 0) r = r.Replace("  ", " ");
        if (r.Length > 14) r = r.Substring(0, 14).Trim();
        return r;
    }

    static string SaveFileStem(string name)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < name.Length; i++)
        {
            char c = name[i];
            if ((c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-') sb.Append(c);
            else if (c == ' ') sb.Append('_');
        }
        if (sb.Length == 0) sb.Append("SAVE");
        return sb.ToString();
    }

    string SavePathForName(string name)
    {
        return Path.Combine(SaveDirectory(), SaveFileStem(name) + ".txt");
    }

    string SaveDirectory()
    {
        return Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "DarkVale", "Saves");
    }

    static string Inv(int v)
    {
        return v.ToString(CultureInfo.InvariantCulture);
    }

    static string Inv(float v)
    {
        return v.ToString("R", CultureInfo.InvariantCulture);
    }

    static string EncodeItem(Item it)
    {
        return it.Name + "|" + it.Short + "|" + it.Glyph + "|" + it.Color.r + "|" + it.Color.g + "|" + it.Color.b + "|" + it.Color.a
            + "|" + Inv(it.Slot) + "|" + Inv(it.Armour) + "|" + Inv(it.Damage) + "|" + Inv(it.Accuracy) + "|" + Inv(it.Heal)
            + "|" + Inv(it.Tier) + "|" + (it.Weapon ? "1" : "0") + "|" + (it.Potion ? "1" : "0");
    }

    static Item DecodeItem(string[] p, int o)
    {
        Item it = new Item();
        it.Name = p[o];
        it.Short = p[o + 1];
        it.Glyph = p[o + 2].Length > 0 ? p[o + 2][0] : '?';
        it.Color = new Color32(
            byte.Parse(p[o + 3], CultureInfo.InvariantCulture),
            byte.Parse(p[o + 4], CultureInfo.InvariantCulture),
            byte.Parse(p[o + 5], CultureInfo.InvariantCulture),
            byte.Parse(p[o + 6], CultureInfo.InvariantCulture));
        it.Slot = int.Parse(p[o + 7], CultureInfo.InvariantCulture);
        it.Armour = int.Parse(p[o + 8], CultureInfo.InvariantCulture);
        it.Damage = int.Parse(p[o + 9], CultureInfo.InvariantCulture);
        it.Accuracy = int.Parse(p[o + 10], CultureInfo.InvariantCulture);
        it.Heal = int.Parse(p[o + 11], CultureInfo.InvariantCulture);
        it.Tier = int.Parse(p[o + 12], CultureInfo.InvariantCulture);
        it.Weapon = p[o + 13] == "1";
        it.Potion = p[o + 14] == "1";
        return it;
    }

    static string EncodeEnemy(Enemy e)
    {
        return e.Kind + "|" + e.Name + "|" + e.Glyph + "|" + Inv(e.X) + "|" + Inv(e.Y) + "|" + Inv(e.Hp) + "|" + Inv(e.MaxHp)
            + "|" + Inv(e.Accuracy) + "|" + Inv(e.Evasion) + "|" + Inv(e.Armour) + "|" + Inv(e.DamageSides) + "|" + Inv(e.DamageBonus)
            + "|" + Inv(e.Sight) + "|" + Inv(e.NoticeRange) + "|" + Inv(e.FleeHp) + "|" + Inv(e.HomeX) + "|" + Inv(e.HomeY)
            + "|" + Inv(e.TargetX) + "|" + Inv(e.TargetY) + "|" + (e.HasTarget ? "1" : "0") + "|" + Inv(e.Cooldown) + "|" + Inv(e.FleeTime)
            + "|" + Inv(e.Memory) + "|" + (e.Broken ? "1" : "0") + "|" + Inv(e.Slow) + "|" + Inv(e.SlowTick) + "|" + (e.Erratic ? "1" : "0")
            + "|" + e.State;
    }

    static Enemy DecodeEnemy(string[] p)
    {
        int o = 1;
        Enemy e = new Enemy();
        e.Kind = (EnemyKind)System.Enum.Parse(typeof(EnemyKind), p[o]);
        e.Name = p[o + 1];
        e.Glyph = p[o + 2].Length > 0 ? p[o + 2][0] : '?';
        e.X = int.Parse(p[o + 3], CultureInfo.InvariantCulture);
        e.Y = int.Parse(p[o + 4], CultureInfo.InvariantCulture);
        e.Hp = int.Parse(p[o + 5], CultureInfo.InvariantCulture);
        e.MaxHp = int.Parse(p[o + 6], CultureInfo.InvariantCulture);
        e.Accuracy = int.Parse(p[o + 7], CultureInfo.InvariantCulture);
        e.Evasion = int.Parse(p[o + 8], CultureInfo.InvariantCulture);
        e.Armour = int.Parse(p[o + 9], CultureInfo.InvariantCulture);
        e.DamageSides = int.Parse(p[o + 10], CultureInfo.InvariantCulture);
        e.DamageBonus = int.Parse(p[o + 11], CultureInfo.InvariantCulture);
        e.Sight = int.Parse(p[o + 12], CultureInfo.InvariantCulture);
        e.NoticeRange = int.Parse(p[o + 13], CultureInfo.InvariantCulture);
        e.FleeHp = int.Parse(p[o + 14], CultureInfo.InvariantCulture);
        e.HomeX = int.Parse(p[o + 15], CultureInfo.InvariantCulture);
        e.HomeY = int.Parse(p[o + 16], CultureInfo.InvariantCulture);
        e.TargetX = int.Parse(p[o + 17], CultureInfo.InvariantCulture);
        e.TargetY = int.Parse(p[o + 18], CultureInfo.InvariantCulture);
        e.HasTarget = p[o + 19] == "1";
        e.Cooldown = int.Parse(p[o + 20], CultureInfo.InvariantCulture);
        e.FleeTime = int.Parse(p[o + 21], CultureInfo.InvariantCulture);
        e.Memory = int.Parse(p[o + 22], CultureInfo.InvariantCulture);
        e.Broken = p[o + 23] == "1";
        e.Slow = int.Parse(p[o + 24], CultureInfo.InvariantCulture);
        e.SlowTick = int.Parse(p[o + 25], CultureInfo.InvariantCulture);
        e.Erratic = p[o + 26] == "1";
        e.State = (EnemyState)System.Enum.Parse(typeof(EnemyState), p[o + 27]);
        return e;
    }

    static string EncodeBits(bool[] a)
    {
        char[] c = new char[a.Length];
        for (int i = 0; i < a.Length; i++) c[i] = a[i] ? '1' : '0';
        return new string(c);
    }

    static bool[] DecodeBits(string s)
    {
        bool[] a = new bool[s.Length];
        for (int i = 0; i < s.Length; i++) a[i] = s[i] == '1';
        return a;
    }

    static string EncodeDigits(byte[] a)
    {
        char[] c = new char[a.Length];
        for (int i = 0; i < a.Length; i++) c[i] = (char)('0' + a[i]);
        return new string(c);
    }

    static byte[] DecodeDigits(string s)
    {
        byte[] a = new byte[s.Length];
        for (int i = 0; i < s.Length; i++) a[i] = (byte)(s[i] - '0');
        return a;
    }

    bool SaveGameTo(string displayName, string path)
    {
        if (!gameActive || (phase != Phase.Pause && phase != Phase.Menu))
        {
            menuMessage = "NO GAME TO SAVE";
            return false;
        }

        try
        {
            Directory.CreateDirectory(SaveDirectory());
            StringBuilder sb = new StringBuilder();
            sb.Append("DARKVALE_SAVE|1\n");
            sb.Append("name|").Append(displayName).Append('\n');
            sb.Append("seed|").Append(seed.ToString(CultureInfo.InvariantCulture)).Append('\n');
            sb.Append("player|").Append(Inv(playerX)).Append('|').Append(Inv(playerY)).Append('\n');
            sb.Append("map|").Append(Inv(mapWidth)).Append('|').Append(Inv(mapHeight)).Append('\n');
            sb.Append("layer|").Append(Inv(currentLayer)).Append('\n');
            sb.Append("indices|").Append(Inv(entryIndex)).Append('|').Append(Inv(hatchIndex)).Append('|').Append(Inv(stairIndex)).Append('|').Append(Inv(islandEntryIndex)).Append('\n');
            sb.Append("counters|").Append(Inv(minotaurShiftCounter)).Append('|').Append(Inv(regenCounter)).Append('\n');
            sb.Append("camera|").Append(cameraFocus ? "1" : "0").Append('|').Append(Inv(camT)).Append('|').Append(Inv(camVel)).Append('\n');
            sb.Append("clock|").Append(Inv(timer)).Append('\n');
            sb.Append("health|").Append(Inv(health != null ? health.Current : 0)).Append('|').Append(Inv(health != null ? health.Bonus : 0)).Append('\n');

            for (int i = 0; i < log.Count; i++)
            {
                sb.Append("log|").Append(log[i]).Append('\n');
            }

            sb.Append("island|").Append(Inv(island.Width)).Append('|').Append(Inv(island.Height)).Append('|')
                .Append(Inv(island.EntryX)).Append('|').Append(Inv(island.EntryY)).Append('|')
                .Append(Inv(island.StartX)).Append('|').Append(Inv(island.StartY)).Append('\n');
            sb.Append("islandCells|").Append(EncodeBits(island.Cells)).Append('\n');
            sb.Append("islandProps|").Append(EncodeDigits(island.Props)).Append('\n');
            sb.Append("islandPath|").Append(EncodeBits(island.Path)).Append('\n');

            sb.Append("dungeonCount|").Append(Inv(dungeonMaps.Count)).Append('\n');
            for (int i = 0; i < dungeonMaps.Count; i++) sb.Append("dmap|").Append(EncodeBits(dungeonMaps[i])).Append('\n');
            for (int i = 0; i < dungeonHatches.Count; i++) sb.Append("dhatch|").Append(Inv(dungeonHatches[i])).Append('\n');
            for (int i = 0; i < dungeonStairs.Count; i++) sb.Append("dstairs|").Append(Inv(dungeonStairs[i])).Append('\n');
            for (int i = 0; i < dungeonChests.Count; i++)
            {
                sb.Append("dchest|").Append(dungeonChests[i] == null ? "NONE" : EncodeDigits(dungeonChests[i])).Append('\n');
            }

            sb.Append("inventoryCount|").Append(Inv(inventory.Count)).Append('\n');
            for (int i = 0; i < inventory.Count; i++) sb.Append("invItem|").Append(EncodeItem(inventory[i])).Append('\n');
            for (int i = 0; i < EquipSlots; i++)
            {
                sb.Append("equip|").Append(Inv(i)).Append('|').Append(equipped[i] == null ? "NONE" : EncodeItem(equipped[i])).Append('\n');
            }

            sb.Append("floorLayers|").Append(Inv(floorItems.Count)).Append('\n');
            for (int layer = 0; layer < floorItems.Count; layer++)
            {
                Dictionary<int, List<Item>> map = floorItems[layer];
                int cells = 0;
                foreach (KeyValuePair<int, List<Item>> kv in map)
                {
                    if (kv.Value != null && kv.Value.Count > 0) cells++;
                }
                sb.Append("floorLayer|").Append(Inv(layer)).Append('|').Append(Inv(cells)).Append('\n');
                foreach (KeyValuePair<int, List<Item>> kv in map)
                {
                    if (kv.Value == null) continue;
                    for (int i = 0; i < kv.Value.Count; i++)
                    {
                        sb.Append("floorItem|").Append(Inv(layer)).Append('|').Append(Inv(kv.Key)).Append('|').Append(EncodeItem(kv.Value[i])).Append('\n');
                    }
                }
            }

            sb.Append("enemyCount|").Append(Inv(enemies.Count)).Append('\n');
            for (int i = 0; i < enemies.Count; i++) sb.Append("enemy|").Append(EncodeEnemy(enemies[i])).Append('\n');

            sb.Append("seen|").Append(EncodeBits(seen)).Append('\n');
            sb.Append("end\n");
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
            menuMessage = "GAME SAVED";
            return true;
        }
        catch
        {
            menuMessage = "SAVE FAILED";
            return false;
        }
    }

    bool TryParseSave(string[] lines, out SaveData data)
    {
        data = new SaveData();
        SaveData d = data;
        if (lines.Length == 0 || lines[0].Trim() != "DARKVALE_SAVE|1") return false;

        int mapCountDeclared = -1;
        int equipCount = 0;
        bool sawEnd = false;

        for (int li = 1; li < lines.Length; li++)
        {
            string line = lines[li];
            if (line.Length == 0) continue;
            string[] p = line.Split('|');
            switch (p[0])
            {
                case "seed":
                    d.Seed = uint.Parse(p[1], CultureInfo.InvariantCulture);
                    break;
                case "player":
                    d.PlayerX = int.Parse(p[1], CultureInfo.InvariantCulture);
                    d.PlayerY = int.Parse(p[2], CultureInfo.InvariantCulture);
                    break;
                case "map":
                    d.MapWidth = int.Parse(p[1], CultureInfo.InvariantCulture);
                    d.MapHeight = int.Parse(p[2], CultureInfo.InvariantCulture);
                    break;
                case "layer":
                    d.CurrentLayer = int.Parse(p[1], CultureInfo.InvariantCulture);
                    break;
                case "indices":
                    d.EntryIndex = int.Parse(p[1], CultureInfo.InvariantCulture);
                    d.HatchIndex = int.Parse(p[2], CultureInfo.InvariantCulture);
                    d.StairIndex = int.Parse(p[3], CultureInfo.InvariantCulture);
                    d.IslandEntryIndex = int.Parse(p[4], CultureInfo.InvariantCulture);
                    break;
                case "counters":
                    d.MinotaurShiftCounter = int.Parse(p[1], CultureInfo.InvariantCulture);
                    d.RegenCounter = int.Parse(p[2], CultureInfo.InvariantCulture);
                    break;
                case "camera":
                    d.CameraFocus = p[1] == "1";
                    d.CamT = float.Parse(p[2], CultureInfo.InvariantCulture);
                    d.CamVel = float.Parse(p[3], CultureInfo.InvariantCulture);
                    break;
                case "clock":
                    d.Timer = float.Parse(p[1], CultureInfo.InvariantCulture);
                    break;
                case "health":
                    d.HealthCurrent = int.Parse(p[1], CultureInfo.InvariantCulture);
                    d.HealthBonus = int.Parse(p[2], CultureInfo.InvariantCulture);
                    break;
                case "log":
                    d.Log.Add(p.Length > 1 ? p[1] : "");
                    break;
                case "island":
                    d.IslandWidth = int.Parse(p[1], CultureInfo.InvariantCulture);
                    d.IslandHeight = int.Parse(p[2], CultureInfo.InvariantCulture);
                    d.IslandEntryX = int.Parse(p[3], CultureInfo.InvariantCulture);
                    d.IslandEntryY = int.Parse(p[4], CultureInfo.InvariantCulture);
                    d.IslandStartX = int.Parse(p[5], CultureInfo.InvariantCulture);
                    d.IslandStartY = int.Parse(p[6], CultureInfo.InvariantCulture);
                    break;
                case "islandCells":
                    d.IslandCells = DecodeBits(p[1]);
                    break;
                case "islandProps":
                    d.IslandProps = DecodeDigits(p[1]);
                    break;
                case "islandPath":
                    d.IslandPath = DecodeBits(p[1]);
                    break;
                case "dungeonCount":
                    mapCountDeclared = int.Parse(p[1], CultureInfo.InvariantCulture);
                    break;
                case "dmap":
                    d.Maps.Add(DecodeBits(p[1]));
                    break;
                case "dhatch":
                    d.Hatches.Add(int.Parse(p[1], CultureInfo.InvariantCulture));
                    break;
                case "dstairs":
                    d.Stairs.Add(int.Parse(p[1], CultureInfo.InvariantCulture));
                    break;
                case "dchest":
                    d.Chests.Add(p[1] == "NONE" ? null : DecodeDigits(p[1]));
                    break;
                case "invItem":
                    d.Inventory.Add(DecodeItem(p, 1));
                    break;
                case "equip":
                    {
                        int slot = int.Parse(p[1], CultureInfo.InvariantCulture);
                        if (slot >= 0 && slot < EquipSlots) d.Equipped[slot] = p[2] == "NONE" ? null : DecodeItem(p, 2);
                        equipCount++;
                        break;
                    }
                case "floorLayer":
                    {
                        int layer = int.Parse(p[1], CultureInfo.InvariantCulture);
                        while (d.Floor.Count <= layer) d.Floor.Add(new Dictionary<int, List<Item>>());
                        break;
                    }
                case "floorItem":
                    {
                        int layer = int.Parse(p[1], CultureInfo.InvariantCulture);
                        int cell = int.Parse(p[2], CultureInfo.InvariantCulture);
                        while (d.Floor.Count <= layer) d.Floor.Add(new Dictionary<int, List<Item>>());
                        Dictionary<int, List<Item>> map = d.Floor[layer];
                        List<Item> stack;
                        if (!map.TryGetValue(cell, out stack))
                        {
                            stack = new List<Item>();
                            map[cell] = stack;
                        }
                        stack.Add(DecodeItem(p, 3));
                        break;
                    }
                case "enemy":
                    d.Enemies.Add(DecodeEnemy(p));
                    break;
                case "seen":
                    d.Seen = DecodeBits(p[1]);
                    break;
                case "end":
                    sawEnd = true;
                    break;
            }
            if (sawEnd) break;
        }

        if (!sawEnd) return false;
        if (mapCountDeclared != d.Maps.Count) return false;
        if (d.Hatches.Count != d.Maps.Count || d.Stairs.Count != d.Maps.Count || d.Chests.Count != d.Maps.Count) return false;
        if (equipCount != EquipSlots) return false;
        if (d.CurrentLayer < 1 || d.MapWidth <= 0 || d.MapHeight <= 0) return false;
        if (d.CurrentLayer > 1 + d.Maps.Count) return false;

        int total = d.MapWidth * d.MapHeight;
        if (d.IslandCells == null || d.IslandProps == null || d.IslandPath == null) return false;
        if (d.IslandCells.Length != d.IslandWidth * d.IslandHeight) return false;
        if (d.IslandProps.Length != d.IslandCells.Length || d.IslandPath.Length != d.IslandCells.Length) return false;
        if (d.Seen == null || d.Seen.Length != total) return false;
        if (d.PlayerX < 0 || d.PlayerY < 0 || d.PlayerX >= d.MapWidth || d.PlayerY >= d.MapHeight) return false;

        if (d.CurrentLayer == 1)
        {
            if (d.MapWidth != d.IslandWidth || d.MapHeight != d.IslandHeight) return false;
        }
        else
        {
            int level = d.CurrentLayer - 2;
            if (level < 0 || level >= d.Maps.Count) return false;
            bool[] cells = d.Maps[level];
            if (cells == null || cells.Length != total) return false;
            if (d.StairIndex < 0 || d.StairIndex >= total) return false;
            if (d.HatchIndex >= total) return false;
            byte[] chests = d.Chests[level];
            if (chests != null && chests.Length != total) return false;
            for (int i = 0; i < d.Enemies.Count; i++)
            {
                Enemy e = d.Enemies[i];
                if (e.X < 0 || e.Y < 0 || e.X >= d.MapWidth || e.Y >= d.MapHeight) return false;
            }
        }

        return true;
    }

    void ApplySave(SaveData d)
    {
        autoExplore = false;
        resting = false;
        holdX = 0;
        holdY = 0;
        holdTime = 0f;
        holdRepeat = 0f;
        lootPanelActive = false;
        lootPanelCell = -1;
        lootLines.Clear();
        lootColors.Clear();
        inventoryActive = false;
        inventorySelected = 0;
        inventoryPane = 0;
        bodySelected = 0;
        savesMenuActive = false;
        nameEntryActive = false;
        deleteConfirmIndex = -1;
        bannerActive = false;
        bannerTime = 0f;
        mapChanged = false;

        seed = d.Seed;
        currentLayer = d.CurrentLayer;
        mapWidth = d.MapWidth;
        mapHeight = d.MapHeight;
        playerX = d.PlayerX;
        playerY = d.PlayerY;
        entryIndex = d.EntryIndex;
        hatchIndex = d.HatchIndex;
        stairIndex = d.StairIndex;
        islandEntryIndex = d.IslandEntryIndex;
        minotaurShiftCounter = d.MinotaurShiftCounter;
        regenCounter = d.RegenCounter;
        cameraFocus = d.CameraFocus;
        camT = d.CamT;
        camVel = d.CamVel;
        timer = d.Timer;

        island = new Island();
        island.Restore(d.IslandWidth, d.IslandHeight, d.IslandCells, d.IslandProps, d.IslandPath, d.IslandEntryX, d.IslandEntryY, d.IslandStartX, d.IslandStartY);

        dungeonMaps.Clear();
        dungeonHatches.Clear();
        dungeonStairs.Clear();
        dungeonChests.Clear();
        for (int i = 0; i < d.Maps.Count; i++) dungeonMaps.Add(d.Maps[i]);
        for (int i = 0; i < d.Hatches.Count; i++) dungeonHatches.Add(d.Hatches[i]);
        for (int i = 0; i < d.Stairs.Count; i++) dungeonStairs.Add(d.Stairs[i]);
        for (int i = 0; i < d.Chests.Count; i++) dungeonChests.Add(d.Chests[i]);

        floorItems.Clear();
        for (int i = 0; i < d.Floor.Count; i++) floorItems.Add(d.Floor[i]);

        inventory.Clear();
        for (int i = 0; i < d.Inventory.Count; i++) inventory.Add(d.Inventory[i]);
        System.Array.Clear(equipped, 0, EquipSlots);
        for (int i = 0; i < EquipSlots; i++) equipped[i] = d.Equipped[i];

        log.Clear();
        for (int i = 0; i < d.Log.Count; i++) log.Add(d.Log[i]);
        if (log.Count > 8) log.RemoveRange(0, log.Count - 8);
        logDirty = true;

        lootTable.Clear();
        BuildLootTable();

        if (currentLayer == 1)
        {
            mapCells = island.Cells;
            mapProps = island.Props;
            mapPath = island.Path;
            mapChests = null;
        }
        else
        {
            int level = currentLayer - 2;
            mapCells = dungeonMaps[level];
            mapProps = null;
            mapPath = null;
            mapChests = dungeonChests[level];
        }

        SetupLayer(true);

        enemies.Clear();
        for (int i = 0; i < d.Enemies.Count; i++) enemies.Add(d.Enemies[i]);

        System.Array.Copy(d.Seen, seen, seen.Length);
        logDirty = true;

        SyncArmourHealth();
        if (health != null) health.Restore(d.HealthBonus, d.HealthCurrent);

        lastPlayerX = -1;
        lastPlayerY = -1;
        Clear();
        System.Array.Clear(drawnState, 0, drawnState.Length);
        UpdateVisibility();
        phase = Phase.Game;
        gameActive = true;
        RenderGame();
    }

    bool LoadSavePath(string path)
    {
        if (!File.Exists(path))
        {
            menuMessage = "NO SAVE FOUND";
            return false;
        }

        try
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            SaveData d;
            if (!TryParseSave(lines, out d))
            {
                menuMessage = "SAVE FILE INVALID";
                return false;
            }
            ApplySave(d);
            menuMessage = "";
            return true;
        }
        catch
        {
            menuMessage = "SAVE FILE INVALID";
            return false;
        }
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

    void ClearScene()
    {
        raw.CopyFrom(background);
        for (int i = 0; i < zbuf.Length; i++) zbuf[i] = int.MinValue;
        System.Array.Clear(marked, 0, marked.Length);
        System.Array.Clear(fuel, 0, fuel.Length);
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
        savesMenuActive = false;
        nameEntryActive = false;
        deleteConfirmIndex = -1;
        Clear();
        DrawMenuText();
        Simulate();
        Render();
    }

    void RefreshMenu()
    {
        if (!IsMenuItemEnabled(menuIndex)) menuIndex = 0;
        Clear();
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
            bool enabled = IsMenuItemEnabled(i);
            Color32 color = !enabled ? disabledColor : selected ? logoColor : menuColor;
            DrawText(MenuItems[i], CenterX(MenuItems[i]), top + step * i, color, selected && enabled);
        }
        if (!string.IsNullOrEmpty(menuMessage))
        {
            int msgY = Mathf.Min(top + step * MenuItems.Length + 1, rows - GlyphHeight - 1);
            DrawText(menuMessage, CenterX(menuMessage), msgY, menuColor, false);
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
        gameActive = true;
        menuMessage = "";
        savesMenuActive = false;
        nameEntryActive = false;
        deleteConfirmIndex = -1;
        cameraFocus = false;
        camT = 0f;
        camVel = 0f;
        regenCounter = 0;
        resting = false;
        log.Clear();
        island = new Island();
        dungeonMaps.Clear();
        dungeonHatches.Clear();
        dungeonStairs.Clear();
        dungeonChests.Clear();
        floorItems.Clear();
        inventory.Clear();
        System.Array.Clear(equipped, 0, EquipSlots);
        SyncArmourHealth();
        if (health != null) health.Heal(health.Max);
        lootTable.Clear();
        BuildLootTable();
        lootPanelActive = false;
        lootPanelCell = -1;
        inventoryActive = false;
        inventorySelected = 0;
        inventoryPane = 0;
        bodySelected = 0;
        EnterLayer(1);
    }

    void EnterLayer(int layer, int spawnIndex = -1)
    {
        autoExplore = false;
        resting = false;
        currentLayer = layer;
        int dungeonLevel = layer - 1;
        if (layer == 1) AddLog("You are outside.");
        else if (dungeonLevel == MinotaurLevel) AddLog("You enter the Minotaur's labyrinth.");
        else AddLog("You enter level " + dungeonLevel + ".");
        mapChanged = false;
        minotaurShiftCounter = 0;
        if (layer == 1)
        {
            if (island.Cells == null) island.Generate(dungeon.Width, dungeon.Height);
            mapWidth = island.Width;
            mapHeight = island.Height;
            mapCells = island.Cells;
            mapProps = island.Props;
            mapPath = island.Path;
            mapChests = null;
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
                int genLevel = dungeonMaps.Count + 1;
                int dw = dungeon.Width;
                int dh = dungeon.Height;
                int stair;
                int hatch;
                byte[] chests;
                if (genLevel == MinotaurLevel)
                {
                    dungeon.GenerateMaze();
                    stair = dungeon.EntryY * dw + dungeon.EntryX;
                    hatch = -1;
                    chests = null;
                }
                else if (genLevel >= CaveFirstLevel && genLevel <= CaveLastLevel)
                {
                    dungeon.GenerateCave();
                    stair = dungeon.EntryY * dw + dungeon.EntryX;
                    hatch = dungeon.ExitY * dw + dungeon.ExitX;
                    chests = BuildCaveChests(dungeon.Cells, dw, dh, stair, hatch);
                }
                else
                {
                    dungeon.Generate();
                    RectInt first = dungeon.Rooms[0];
                    RectInt last = dungeon.Rooms[Mathf.Max(0, dungeon.RoomCount - 1)];
                    stair = (first.y + first.height / 2) * dw + first.x + first.width / 2;
                    hatch = (last.y + last.height / 2) * dw + last.x + last.width / 2;
                    chests = BuildChests(dungeon.Cells, dungeon.Rooms, dungeon.RoomCount, dw, dh, stair, hatch);
                }
                dungeonMaps.Add(dungeon.Cells);
                dungeonStairs.Add(stair);
                dungeonHatches.Add(hatch);
                dungeonChests.Add(chests);
            }
            mapWidth = dungeon.Width;
            mapHeight = dungeon.Height;
            mapCells = dungeonMaps[level];
            mapProps = null;
            mapPath = null;
            mapChests = dungeonChests[level];
            entryIndex = -1;
            hatchIndex = dungeonHatches[level];
            stairIndex = dungeonStairs[level];
            int spawn = spawnIndex >= 0 ? spawnIndex : stairIndex;
            if (dungeonLevel == MinotaurLevel && spawnIndex < 0)
            {
                int adj = AdjacentFloor(stairIndex);
                if (adj >= 0) spawn = adj;
            }
            playerX = spawn % mapWidth;
            playerY = spawn / mapWidth;
        }

        SetupLayer();
    }

    int AdjacentFloor(int cell)
    {
        int x = cell % mapWidth;
        int y = cell / mapWidth;
        for (int d = 0; d < 8; d++)
        {
            int nx = x + DirX[d];
            int ny = y + DirY[d];
            if (nx < 0 || ny < 0 || nx >= mapWidth || ny >= mapHeight) continue;
            int n = ny * mapWidth + nx;
            if (!mapCells[n]) continue;
            if (ChestAt(n) != 0) continue;
            return n;
        }
        return -1;
    }

    void SetupLayer(bool loading = false)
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
        shiftSeen = new int[total];
        shiftQueue = new int[total];
        enemies.Clear();

        for (int y = 0; y < mapHeight; y++)
        {
            for (int x = 0; x < mapWidth; x++)
            {
                walls[y * mapWidth + x] = IsWall(x, y);
            }
        }

        RebuildProjection();
        if (loading) return;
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
        DrawBannerText();
        Simulate();
        Render(apply);
    }

    void DrawBannerText()
    {
        string text = currentLayer == 1 ? "1 OUTSIDE" : (currentLayer == MinotaurLayer ? "20 MINOTAUR" : currentLayer + " DUNGEON " + (currentLayer - 1));
        int y = Mathf.Max(2, rows / 12);
        DrawText(text, CenterX(text), y, logoColor, true);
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

        if (lootPanelActive)
        {
            if (kb.anyKey.wasPressedThisFrame)
            {
                lootPanelActive = false;
                lootPanelCell = -1;
                RedrawGame();
                if (bannerActive) DrawLayerBanner();
            }
            return;
        }

        if (inventoryActive)
        {
            UpdateInventory();
            return;
        }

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
            if (currentLayer == MinotaurLayer)
            {
                EndGame("YOU ESCAPED");
                return;
            }
            int prev = currentLayer - 1;
            int spawn = prev == 1 ? islandEntryIndex : dungeonHatches[prev - 2];
            EnterLayer(prev, spawn);
            return;
        }

        if (kb.eKey.wasPressedThisFrame)
        {
            if (!TryOpenChest())
            {
                UpdateVisibility();
                RenderGame();
            }
            return;
        }

        if (kb.qKey.wasPressedThisFrame)
        {
            ShowInventory();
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
                    if (phase != Phase.Game) return;
                    acted = true;
                }
                else if (mapCells[ny * mapWidth + nx])
                {
                    if (ChestAt(ny * mapWidth + nx) != 0)
                    {
                        if (log.Count == 0 || log[log.Count - 1] != "The chest is in the way.") AddLog("The chest is in the way.");
                    }
                    else
                    {
                        playerX = nx;
                        playerY = ny;
                        PickupFloorItemsAt(ny * mapWidth + nx);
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
        }

        if (dx != 0 || dy != 0 || wait) autoExplore = false;

        if (autoExplore)
        {
            autoTimer += Time.deltaTime;
            if (autoTimer >= autoStepDelay)
            {
                autoTimer = 0f;
                int next = AutoStep();
                if (next < 0 || EnemyAt(next) >= 0 || ChestAt(next) != 0)
                {
                    autoExplore = false;
                }
                else
                {
                    playerX = next % mapWidth;
                    playerY = next / mapWidth;
                    PickupFloorItemsAt(next);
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
            if (currentLayer == MinotaurLayer)
            {
                minotaurShiftCounter++;
                if (minotaurShiftCounter >= WallShiftTurns)
                {
                    minotaurShiftCounter = 0;
                    ShiftMinotaurWalls();
                }
            }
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

        bool full = cameraChanged || (moved && camT > 0f) || mapChanged;
        if (full)
        {
            if (moved && camT > 0f) RebuildProjection();
            if (bannerActive) ClearScene();
            else Clear();
            System.Array.Clear(drawnState, 0, drawnState.Length);
            lastPlayerX = -1;
            lastPlayerY = -1;
            mapChanged = false;
            UpdateVisibility();
            if (RenderGame(false))
            {
                if (bannerActive)
                {
                    DrawBannerText();
                    timer += Time.deltaTime * fireSpeed;
                    if (timer >= 1f)
                    {
                        timer -= 1f;
                        Simulate();
                    }
                    System.Array.Clear(prevHeat, 0, prevHeat.Length);
                    Render(false);
                }
                pendingUpload = true;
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
        if (ChestAt(to) != 0) return;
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
        else if (ChestAt(i) != 0)
        {
            int scale = Mathf.Max(1, size * 2 / 3);
            int gw = GlyphWidth * scale;
            int gh = GlyphHeight * scale;
            x0 = px - gw / 2 - 1;
            y0 = py - gh / 2 - 1;
            x1 = px + gw / 2 + 1;
            y1 = py + gh / 2 + 1;
        }
        else if (TopFloorItem(i) != null)
        {
            int scale = Mathf.Max(1, size * 2 / 3);
            int gw = GlyphWidth * scale;
            int gh = GlyphHeight * scale;
            x0 = px - gw / 2 - 1;
            y0 = py - gh / 2 - 1;
            x1 = px + gw / 2 + 1;
            y1 = py + gh / 2 + 1;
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
        Item floorItem = TopFloorItem(i);

        if (floorItem != null)
        {
            ClearCellPx(i);
            DrawGlyph(floorItem.Glyph, px, py, Mathf.Max(1, size * 2 / 3), lit ? floorItem.Color : fogColor);
        }
        else if (i == entryIndex)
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
        else if (ChestAt(i) != 0)
        {
            ClearCellPx(i);
            bool opened = ChestAt(i) == 2;
            Color32 c = lit ? (opened ? fogColor : chestColor) : fogColor;
            DrawGlyph('+', px, py, Mathf.Max(1, size * 2 / 3), c);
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

    static readonly EnemyKind[] Tier1 = { EnemyKind.Rat, EnemyKind.Rat, EnemyKind.Kobold, EnemyKind.Kobold, EnemyKind.Bat, EnemyKind.Goblin };
    static readonly EnemyKind[] Tier2 = { EnemyKind.Kobold, EnemyKind.Goblin, EnemyKind.Goblin, EnemyKind.Bat, EnemyKind.Gnoll, EnemyKind.Skeleton };
    static readonly EnemyKind[] Tier3 = { EnemyKind.Goblin, EnemyKind.Gnoll, EnemyKind.Gnoll, EnemyKind.Skeleton, EnemyKind.Zombie, EnemyKind.Imp };
    static readonly EnemyKind[] Tier4 = { EnemyKind.Gnoll, EnemyKind.Skeleton, EnemyKind.Skeleton, EnemyKind.Zombie, EnemyKind.Imp, EnemyKind.Orc };
    static readonly EnemyKind[] Tier5 = { EnemyKind.Skeleton, EnemyKind.Zombie, EnemyKind.Imp, EnemyKind.Orc, EnemyKind.Orc, EnemyKind.Ogre };
    static readonly EnemyKind[] Tier6 = { EnemyKind.Zombie, EnemyKind.Imp, EnemyKind.Imp, EnemyKind.Orc, EnemyKind.Orc, EnemyKind.Ogre, EnemyKind.Ogre };

    EnemyKind PickEnemyKind(int depth)
    {
        if (depth <= 2) return Tier1[Rand(Tier1.Length)];
        if (depth <= 5) return Tier2[Rand(Tier2.Length)];
        if (depth <= 8) return Tier3[Rand(Tier3.Length)];
        if (depth <= 12) return Tier4[Rand(Tier4.Length)];
        if (depth <= 16) return Tier5[Rand(Tier5.Length)];
        return Tier6[Rand(Tier6.Length)];
    }

    void SpawnEnemies()
    {
        enemies.Clear();
        int total = mapWidth * mapHeight;
        if (currentLayer == MinotaurLayer)
        {
            int spawn = FarthestFloorFromPlayer();
            if (spawn < 0) spawn = playerY * mapWidth + playerX;
            Enemy boss = Enemy.Create(EnemyKind.Minotaur, spawn % mapWidth, spawn / mapWidth);
            boss.State = EnemyState.Hunting;
            boss.HasTarget = false;
            enemies.Add(boss);
            return;
        }
        int floorCells = 0;
        for (int i = 0; i < total; i++) if (mapCells[i]) floorCells++;
        int depth = Mathf.Max(1, currentLayer - 1);
        int count = currentLayer == 1 ? 0 : Mathf.Clamp(1 + depth / 2 + floorCells / 500, 2, 12);
        int placed = 0;
        int guard = 0;
        while (placed < count && guard < total * 8)
        {
            guard++;
            int i = Rand(total);
            if (!mapCells[i]) continue;
            if (HasProp(i)) continue;
            if (ChestAt(i) != 0) continue;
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

    int FarthestFloorFromPlayer()
    {
        int total = mapWidth * mapHeight;
        for (int i = 0; i < total; i++) enemyDist[i] = -1;
        int start = playerY * mapWidth + playerX;
        int head = 0;
        int tail = 0;
        enemyDist[start] = 0;
        enemyQueue[tail++] = start;
        int far = -1;
        int farD = -1;
        while (head < tail)
        {
            int i = enemyQueue[head++];
            int d = enemyDist[i];
            if (i != start && i != stairIndex && d > farD)
            {
                farD = d;
                far = i;
            }
            int x = i % mapWidth;
            int y = i / mapWidth;
            if (x > 0 && mapCells[i - 1] && enemyDist[i - 1] < 0) { enemyDist[i - 1] = d + 1; enemyQueue[tail++] = i - 1; }
            if (x < mapWidth - 1 && mapCells[i + 1] && enemyDist[i + 1] < 0) { enemyDist[i + 1] = d + 1; enemyQueue[tail++] = i + 1; }
            if (y > 0 && mapCells[i - mapWidth] && enemyDist[i - mapWidth] < 0) { enemyDist[i - mapWidth] = d + 1; enemyQueue[tail++] = i - mapWidth; }
            if (y < mapHeight - 1 && mapCells[i + mapWidth] && enemyDist[i + mapWidth] < 0) { enemyDist[i + mapWidth] = d + 1; enemyQueue[tail++] = i + mapWidth; }
        }
        return far;
    }

    byte[] BuildCaveChests(bool[] cells, int w, int h, int stair, int hatch)
    {
        byte[] chests = new byte[w * h];
        int target = 2 + Rand(2);
        int placed = 0;
        int guard = 0;
        while (placed < target && guard < w * h)
        {
            guard++;
            int x = 1 + Rand(Mathf.Max(1, w - 2));
            int y = 1 + Rand(Mathf.Max(1, h - 2));
            int i = y * w + x;
            if (!cells[i] || i == stair || i == hatch || chests[i] != 0) continue;
            int neighbors = 0;
            if (x > 0 && cells[i - 1]) neighbors++;
            if (x < w - 1 && cells[i + 1]) neighbors++;
            if (y > 0 && cells[i - w]) neighbors++;
            if (y < h - 1 && cells[i + w]) neighbors++;
            if (neighbors < 3) continue;
            chests[i] = 1;
            placed++;
        }
        return chests;
    }

    void ShiftMinotaurWalls()
    {
        int w = mapWidth;
        int h = mapHeight;
        bool changed = false;
        int opens = 3 + Rand(2);
        int closes = 2 + Rand(2);
        int playerIndex = playerY * w + playerX;

        for (int k = 0; k < opens; k++)
        {
            for (int tries = 0; tries < 100; tries++)
            {
                int x;
                int y;
                if (Rand(10) < 7)
                {
                    x = playerX + Rand(19) - 9;
                    y = playerY + Rand(19) - 9;
                }
                else
                {
                    x = 1 + Rand(w - 2);
                    y = 1 + Rand(h - 2);
                }
                if (x < 1 || y < 1 || x >= w - 1 || y >= h - 1) continue;
                int i = y * w + x;
                if (mapCells[i]) continue;
                if (!HasOrthoFloor(x, y)) continue;
                mapCells[i] = true;
                changed = true;
                break;
            }
        }

        for (int k = 0; k < closes; k++)
        {
            for (int tries = 0; tries < 100; tries++)
            {
                int x;
                int y;
                if (Rand(10) < 7)
                {
                    x = playerX + Rand(19) - 9;
                    y = playerY + Rand(19) - 9;
                }
                else
                {
                    x = 1 + Rand(w - 2);
                    y = 1 + Rand(h - 2);
                }
                if (x < 1 || y < 1 || x >= w - 1 || y >= h - 1) continue;
                int i = y * w + x;
                if (!mapCells[i]) continue;
                if (i == playerIndex || i == stairIndex || i == entryIndex || i == hatchIndex) continue;
                if (ChestAt(i) != 0) continue;
                if (EnemyAt(i) >= 0) continue;
                if (x == playerX && Mathf.Abs(y - playerY) == 1) continue;
                if (y == playerY && Mathf.Abs(x - playerX) == 1) continue;
                mapCells[i] = false;
                if (!AllFloorConnected(playerIndex))
                {
                    mapCells[i] = true;
                    continue;
                }
                changed = true;
                break;
            }
        }

        if (!changed) return;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                walls[i] = IsWall(x, y);
            }
        }
        mapChanged = true;
        AddLog("The walls shift.");
    }

    bool HasOrthoFloor(int x, int y)
    {
        if (x > 0 && mapCells[y * mapWidth + x - 1]) return true;
        if (x < mapWidth - 1 && mapCells[y * mapWidth + x + 1]) return true;
        if (y > 0 && mapCells[(y - 1) * mapWidth + x]) return true;
        if (y < mapHeight - 1 && mapCells[(y + 1) * mapWidth + x]) return true;
        return false;
    }

    bool AllFloorConnected(int start)
    {
        int total = mapWidth * mapHeight;
        System.Array.Clear(shiftSeen, 0, total);
        int expected = 0;
        for (int i = 0; i < total; i++) if (mapCells[i]) expected++;
        if (!mapCells[start]) return false;

        int head = 0;
        int tail = 0;
        shiftSeen[start] = 1;
        shiftQueue[tail++] = start;
        int reached = 0;
        while (head < tail)
        {
            int i = shiftQueue[head++];
            reached++;
            int x = i % mapWidth;
            int y = i / mapWidth;
            if (x > 0 && mapCells[i - 1] && shiftSeen[i - 1] == 0) { shiftSeen[i - 1] = 1; shiftQueue[tail++] = i - 1; }
            if (x < mapWidth - 1 && mapCells[i + 1] && shiftSeen[i + 1] == 0) { shiftSeen[i + 1] = 1; shiftQueue[tail++] = i + 1; }
            if (y > 0 && mapCells[i - mapWidth] && shiftSeen[i - mapWidth] == 0) { shiftSeen[i - mapWidth] = 1; shiftQueue[tail++] = i - mapWidth; }
            if (y < mapHeight - 1 && mapCells[i + mapWidth] && shiftSeen[i + mapWidth] == 0) { shiftSeen[i + mapWidth] = 1; shiftQueue[tail++] = i + mapWidth; }
        }
        return reached == expected;
    }

    byte[] BuildChests(bool[] cells, RectInt[] rooms, int roomCount, int w, int h, int stair, int hatch)
    {
        byte[] chests = new byte[w * h];
        if (roomCount <= 0) return chests;

        int target = Mathf.Clamp(roomCount / 3, 1, 4);
        int placed = 0;
        int guard = 0;
        while (placed < target && guard < roomCount * 16)
        {
            guard++;
            RectInt r = rooms[Rand(roomCount)];
            int x = r.x + 1 + Rand(Mathf.Max(1, r.width - 2));
            int y = r.y + 1 + Rand(Mathf.Max(1, r.height - 2));
            if (x < 0 || y < 0 || x >= w || y >= h) continue;
            int idx = y * w + x;
            if (!cells[idx]) continue;
            if (idx == stair || idx == hatch) continue;
            if (x == r.x + r.width / 2 && y == r.y + r.height / 2) continue;
            if (chests[idx] != 0) continue;
            chests[idx] = 1;
            placed++;
        }
        return chests;
    }

    byte ChestAt(int i)
    {
        return mapChests != null ? mapChests[i] : (byte)0;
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
            bool sees = CanSeePlayer(e) || HearsPlayer(e) || e.Kind == EnemyKind.Minotaur;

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
            if (dx * dx + dy * dy > 9) continue;
            Alert(o);
        }
    }

    void MoveEnemy(Enemy e, int cell)
    {
        e.X = cell % mapWidth;
        e.Y = cell / mapWidth;
        EnemyTryEquip(e, cell);
    }

    Dictionary<int, List<Item>> FloorMap()
    {
        while (floorItems.Count <= currentLayer)
        {
            floorItems.Add(new Dictionary<int, List<Item>>());
        }
        return floorItems[currentLayer];
    }

    List<Item> FloorStack(int cell)
    {
        if (currentLayer < 0 || currentLayer >= floorItems.Count) return null;
        List<Item> stack;
        if (floorItems[currentLayer].TryGetValue(cell, out stack) && stack.Count > 0) return stack;
        return null;
    }

    Item TopFloorItem(int cell)
    {
        List<Item> stack = FloorStack(cell);
        return stack != null ? stack[stack.Count - 1] : null;
    }

    void AddFloorItem(Item it, int cell)
    {
        if (it == null) return;
        Dictionary<int, List<Item>> map = FloorMap();
        List<Item> stack;
        if (!map.TryGetValue(cell, out stack))
        {
            stack = new List<Item>();
            map[cell] = stack;
        }
        stack.Add(it);
    }

    void PickupFloorItemsAt(int cell)
    {
        Dictionary<int, List<Item>> map = FloorMap();
        List<Item> stack;
        if (!map.TryGetValue(cell, out stack) || stack.Count == 0) return;

        bool full = false;
        while (stack.Count > 0)
        {
            if (inventory.Count >= InventorySlots)
            {
                full = true;
                break;
            }
            Item it = stack[stack.Count - 1];
            stack.RemoveAt(stack.Count - 1);
            inventory.Add(it);
            AddLog("You pick up the " + it.Name + ".");
        }

        if (stack.Count == 0) map.Remove(cell);
        if (full && (log.Count == 0 || log[log.Count - 1] != "Your pack is full.")) AddLog("Your pack is full.");
    }

    void EnemyTryEquip(Enemy e, int cell)
    {
        Dictionary<int, List<Item>> map = FloorMap();
        List<Item> stack;
        if (!map.TryGetValue(cell, out stack) || stack.Count == 0) return;

        for (int i = stack.Count - 1; i >= 0; i--)
        {
            Item it = stack[i];
            if (it.Potion || it.Slot < 0) continue;
            if (Rand(2) != 0) return;
            stack.RemoveAt(i);
            if (stack.Count == 0) map.Remove(cell);
            if (it.Weapon)
            {
                e.DamageBonus += it.Damage;
            }
            else
            {
                int hp = Mathf.Max(1, (it.Armour + 1) / 2);
                e.MaxHp += hp;
                e.Hp += hp;
            }
            if (visible != null && cell >= 0 && cell < visible.Length && visible[cell])
            {
                AddLog("The " + e.Name + " equips the " + it.Name + ".");
            }
            return;
        }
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
                if (ChestAt(n) != 0) continue;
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
            if (ChestAt(n) != 0) continue;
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
            if (ChestAt(n) != 0) continue;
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

        int dmg = DamageRoll(e.DamageSides, e.DamageBonus, PlayerArmour + EquippedArmour());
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
        if (!HitRoll(PlayerAccuracy + EquippedAccuracyBonus(), e.Evasion))
        {
            AddLog("You miss the " + e.Name + ".");
            Alert(e);
            WakePack(e);
            return;
        }

        int dmg = DamageRoll(PlayerDamageSides + EquippedDamageBonus(), 0, e.Armour);
        e.Hp -= dmg;
        if (e.Hp <= 0)
        {
            e.Hp = 0;
            AddLog("You kill the " + e.Name + ".");
            WakePack(e);
            if (e.Kind == EnemyKind.Minotaur)
            {
                EndGame("MINOTAUR SLAIN");
            }
            return;
        }

        AddLog("You hit the " + e.Name + " for " + dmg + ".");
        Alert(e);
        WakePack(e);
    }

    bool HitRoll(int accuracy, int evasion)
    {
        int roll = Rand(20) + 1;
        if (roll == 1) return false;
        if (roll == 20) return true;
        return roll + accuracy >= 10 + evasion;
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
                if (ChestAt(n) != 0) continue;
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
        gameActive = false;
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

    void EndGame(string title)
    {
        gameActive = false;
        autoExplore = false;
        resting = false;
        holdX = 0;
        holdY = 0;
        holdTime = 0f;
        holdRepeat = 0f;
        phase = Phase.End;
        ShowEnd(title);
    }

    void ShowEnd(string title)
    {
        Clear();
        int y = CenterY();
        DrawText(title, CenterX(title), y, logoColor, true);
        DrawText("PRESS ANY KEY", CenterX("PRESS ANY KEY"), y + GlyphHeight + 4, menuColor, false);
        Simulate();
        Render();
    }

    void UpdateDead()
    {
        Keyboard kb = Keyboard.current;
        if (!kb.anyKey.wasPressedThisFrame) return;
        if (health != null)
        {
            health.SetBonus(0);
            health.Heal(health.BaseMax);
        }
        QuitToMenu();
    }

    void AddLog(string s)
    {
        if (string.IsNullOrEmpty(s)) return;
        log.Add(s);
        if (log.Count > 8) log.RemoveAt(0);
        logDirty = true;
    }

    bool TryOpenChest()
    {
        int cell = -1;
        bool sawOpen = false;
        int here = playerY * mapWidth + playerX;
        if (ChestAt(here) == 1)
        {
            cell = here;
        }
        else
        {
            for (int d = 0; d < 8 && cell < 0; d++)
            {
                int nx = playerX + DirX[d];
                int ny = playerY + DirY[d];
                if (nx < 0 || ny < 0 || nx >= mapWidth || ny >= mapHeight) continue;
                int idx = ny * mapWidth + nx;
                if (ChestAt(idx) == 2) sawOpen = true;
                if (ChestAt(idx) != 1) continue;
                if (!seen[idx]) continue;
                cell = idx;
            }
        }

        if (cell < 0)
        {
            AddLog(sawOpen ? "The chest is empty." : "There is no chest here.");
            return false;
        }

        if (inventory.Count >= InventorySlots)
        {
            AddLog("Your pack is full.");
            return false;
        }

        mapChests[cell] = 2;
        AddLog("You open the chest.");
        RollLoot();
        lootPanelActive = true;
        lootPanelCell = cell;
        RedrawWithLoot();
        return true;
    }

    void BuildLootTable()
    {
        lootTable.Clear();
        string[] mats = { "LEATHER", "IRON", "STEEL", "RUNED" };
        Color32[] matColors =
        {
            new Color32(150, 105, 60, 255),
            new Color32(150, 155, 165, 255),
            new Color32(200, 210, 225, 255),
            new Color32(170, 120, 220, 255)
        };
        int[] matArmour = { 1, 2, 3, 4 };
        string[] bases = { "HELMET", "COIF", "CUIRASS", "GAMBESON", "PAULDRON L", "PAULDRON R", "BRACER L", "BRACER R", "GREAVE L", "GREAVE R", "BOOT L", "BOOT R" };
        string[] shortNames = { "HELMET", "COIF", "PLATE", "TUNIC", "PAULD", "PAULD", "BRACER", "BRACER", "GREAVE", "GREAVE", "BOOT", "BOOT" };
        int[] slots = { SlotHead, SlotNeck, SlotChest, SlotTorso, SlotArmL, SlotArmR, SlotHandL, SlotHandR, SlotLegL, SlotLegR, SlotFootL, SlotFootR };
        char[] glyphs = { 'H', 'N', 'C', 'T', 'A', 'A', 'G', 'G', 'L', 'L', 'B', 'B' };

        for (int m = 0; m < mats.Length; m++)
        {
            for (int b = 0; b < bases.Length; b++)
            {
                AddTemplate(mats[m] + " " + bases[b], shortNames[b], glyphs[b], matColors[m], slots[b], matArmour[m], 0, false, false, 0, 0, m);
            }
            AddTemplate(mats[m] + " SHIELD", "SHIELD", 'D', matColors[m], SlotShield, matArmour[m] + 1, 0, false, false, 0, 0, m);
            AddTemplate(mats[m] + " CLOAK", "CLOAK", 'C', matColors[m], SlotCloak, (matArmour[m] + 1) / 2, 0, false, false, 0, 0, m);
        }

        string[] ringMats = { "COPPER", "SILVER", "GOLD", "RUNED" };
        Color32[] ringColors =
        {
            new Color32(190, 120, 70, 255),
            new Color32(195, 200, 210, 255),
            new Color32(240, 205, 90, 255),
            new Color32(170, 120, 220, 255)
        };
        int[] ringArmour = { 1, 2, 2, 3 };
        for (int m = 0; m < ringMats.Length; m++)
        {
            AddTemplate(ringMats[m] + " RING", "RING", 'O', ringColors[m], SlotRing, ringArmour[m], 0, false, false, 0, 0, m);
        }

        AddTemplate("IRON SWORD", "SWORD", '/', lootWeaponColor, SlotWeapon, 0, 2, true, false, 1, 0, 0);
        AddTemplate("STEEL SWORD", "SWORD", '/', lootWeaponColor, SlotWeapon, 0, 3, true, false, 1, 0, 2);
        AddTemplate("IRON AXE", "AXE", '+', lootWeaponColor, SlotWeapon, 0, 3, true, false, 0, 0, 0);
        AddTemplate("STEEL AXE", "AXE", '+', lootWeaponColor, SlotWeapon, 0, 4, true, false, 0, 0, 2);
        AddTemplate("HEAL POISON", "HEAL", 'o', lootPotionColor, -1, 0, 0, false, true, 0, 5, 0);
        AddTemplate("GREATER HEAL", "HEAL", 'o', lootPotionColor, -1, 0, 0, false, true, 0, 12, 1);
    }

    void AddTemplate(string name, string shortName, char glyph, Color32 color, int slot, int armour, int damage, bool weapon, bool potion, int accuracy = 0, int heal = 0, int tier = 0)
    {
        Item it = new Item();
        it.Name = name;
        it.Short = shortName;
        it.Glyph = glyph;
        it.Color = color;
        it.Slot = slot;
        it.Armour = armour;
        it.Damage = damage;
        it.Accuracy = accuracy;
        it.Heal = heal;
        it.Tier = tier;
        it.Weapon = weapon;
        it.Potion = potion;
        lootTable.Add(it);
    }

    Item CloneItem(Item t)
    {
        Item it = new Item();
        it.Name = t.Name;
        it.Short = t.Short;
        it.Glyph = t.Glyph;
        it.Color = t.Color;
        it.Slot = t.Slot;
        it.Armour = t.Armour;
        it.Damage = t.Damage;
        it.Accuracy = t.Accuracy;
        it.Heal = t.Heal;
        it.Tier = t.Tier;
        it.Weapon = t.Weapon;
        it.Potion = t.Potion;
        return it;
    }

    int LootWeight(Item t, int targetTier)
    {
        if (t.Tier == targetTier) return 6;
        if (t.Tier == targetTier - 1) return 2;
        if (t.Tier == targetTier + 1) return 1;
        return 0;
    }

    void RollLoot()
    {
        lootLines.Clear();
        lootColors.Clear();
        if (lootTable.Count == 0) BuildLootTable();

        int depth = Mathf.Max(1, currentLayer - 1);
        int targetTier = Mathf.Clamp(depth / 5, 0, 3);
        int totalWeight = 0;
        for (int i = 0; i < lootTable.Count; i++) totalWeight += LootWeight(lootTable[i], targetTier);

        Item t = lootTable[0];
        if (totalWeight > 0)
        {
            int roll = Rand(totalWeight);
            for (int i = 0; i < lootTable.Count; i++)
            {
                int w = LootWeight(lootTable[i], targetTier);
                if (roll < w)
                {
                    t = lootTable[i];
                    break;
                }
                roll -= w;
            }
        }

        Item it = CloneItem(t);
        inventory.Add(it);
        lootLines.Add(it.Glyph + " " + it.Name);
        lootColors.Add(it.Color);
    }

    void RedrawWithLoot()
    {
        Clear();
        System.Array.Clear(drawnState, 0, drawnState.Length);
        lastPlayerX = -1;
        lastPlayerY = -1;
        UpdateVisibility();
        RenderGame(false);
        DrawLootPanel();
        pendingUpload = true;
    }

    void DrawLootPanel()
    {
        if (!lootPanelActive || lootPanelCell < 0) return;
        int scale = Mathf.Max(2, cell / 2);
        int pad = Mathf.Max(12, scale * 4);
        int lineH = GlyphHeight * scale + Mathf.Max(2, scale);
        string title = "LOOT";
        string hint = "PRESS ANY KEY";
        int textW = PixelTextWidth(title, scale);
        int hintW = PixelTextWidth(hint, scale);
        if (hintW > textW) textW = hintW;
        for (int i = 0; i < lootLines.Count; i++)
        {
            int w = PixelTextWidth(lootLines[i], scale);
            if (w > textW) textW = w;
        }

        int panelW = textW + pad * 2;
        int panelH = pad * 2 + lineH * (lootLines.Count + 2);
        int viewH = height - HudHeight();

        int ax = cellPx[lootPanelCell];
        int ay = cellPy[lootPanelCell];
        int gap = cellSize[lootPanelCell] + 4;
        int x0 = ax - panelW / 2;
        int y0 = ay - gap - panelH;
        if (y0 < 2) y0 = ay + gap;
        if (x0 < 2) x0 = 2;
        if (x0 + panelW > width - 2) x0 = width - 2 - panelW;
        if (y0 + panelH > viewH - 2) y0 = viewH - 2 - panelH;
        if (y0 < 2) y0 = 2;

        DrawPanelBox(x0, y0, panelW, panelH);

        int ty = y0 + pad;
        int titleX = x0 + (panelW - PixelTextWidth(title, scale)) / 2;
        DrawPanelText(title, titleX, ty, scale, panelFrameColor);
        DrawPanelLine(x0 + pad, ty + lineH - Mathf.Max(1, scale / 2), panelW - pad * 2);

        for (int i = 0; i < lootLines.Count; i++)
        {
            int lx = x0 + (panelW - PixelTextWidth(lootLines[i], scale)) / 2;
            DrawPanelText(lootLines[i], lx, ty + lineH * (i + 1), scale, lootColors[i]);
        }

        int hintX = x0 + (panelW - hintW) / 2;
        DrawPanelText(hint, hintX, ty + lineH * (lootLines.Count + 1), scale, menuColor);
    }

    void ShowInventory()
    {
        inventoryActive = true;
        inventoryPane = 0;
        if (inventorySelected >= InventorySlots) inventorySelected = 0;
        if (bodySelected >= EquipSlots) bodySelected = 0;
        RedrawWithInventory();
    }

    void RedrawWithInventory()
    {
        Clear();
        System.Array.Clear(drawnState, 0, drawnState.Length);
        lastPlayerX = -1;
        lastPlayerY = -1;
        UpdateVisibility();
        RenderGame(false);
        DrawInventoryPanel();
        pendingUpload = true;
    }

    void UpdateInventory()
    {
        Keyboard kb = Keyboard.current;
        bool changed = false;

        if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.iKey.wasPressedThisFrame)
        {
            if (inventoryPane == 0) inventorySelected = (inventorySelected + InventorySlots - 1) % InventorySlots;
            else bodySelected = (bodySelected + EquipSlots - 1) % EquipSlots;
            changed = true;
        }
        if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame || kb.kKey.wasPressedThisFrame)
        {
            if (inventoryPane == 0) inventorySelected = (inventorySelected + 1) % InventorySlots;
            else bodySelected = (bodySelected + 1) % EquipSlots;
            changed = true;
        }
        if (kb.rightArrowKey.wasPressedThisFrame || kb.lKey.wasPressedThisFrame)
        {
            inventoryPane = 1;
            changed = true;
        }
        if (kb.leftArrowKey.wasPressedThisFrame || kb.jKey.wasPressedThisFrame)
        {
            inventoryPane = 0;
            changed = true;
        }
        if (kb.eKey.wasPressedThisFrame)
        {
            if (inventoryPane == 0 && inventorySelected < inventory.Count && inventory[inventorySelected].Potion)
            {
                UseSelected();
            }
            else
            {
                EquipSelected();
            }
            changed = true;
        }
        if (kb.dKey.wasPressedThisFrame)
        {
            DropSelected();
            changed = true;
        }
        if (kb.qKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame)
        {
            inventoryActive = false;
            RedrawGame();
            if (bannerActive) DrawLayerBanner();
            return;
        }

        if (changed) RedrawWithInventory();
    }

    void UseSelected()
    {
        if (inventorySelected >= inventory.Count) return;
        Item it = inventory[inventorySelected];
        if (it.Heal > 0 && health != null && health.Current >= health.Max)
        {
            AddLog("You are already at full health.");
            return;
        }
        if (it.Heal > 0 && health != null) health.Heal(it.Heal);
        inventory.RemoveAt(inventorySelected);
        if (inventorySelected >= inventory.Count && inventorySelected > 0) inventorySelected--;
        AddLog("You drink the " + it.Name + ".");
        if (it.Heal > 0) AddLog("You feel better.");
    }

    void EquipSelected()
    {
        if (inventoryPane == 0)
        {
            if (inventorySelected >= inventory.Count) return;
            Item it = inventory[inventorySelected];
            if (it.Slot < 0 || it.Potion)
            {
                AddLog("You cannot equip that.");
                return;
            }
            inventory.RemoveAt(inventorySelected);
            Item prev = equipped[it.Slot];
            equipped[it.Slot] = it;
            if (prev != null) inventory.Add(prev);
            if (inventorySelected >= InventorySlots) inventorySelected = InventorySlots - 1;
            SyncArmourHealth();
            AddLog("You equip the " + it.Name + ".");
        }
        else
        {
            Item it = equipped[bodySelected];
            if (it == null)
            {
                AddLog("Nothing is equipped there.");
                return;
            }
            if (inventory.Count >= InventorySlots)
            {
                AddLog("Your pack is full.");
                return;
            }
            equipped[bodySelected] = null;
            inventory.Add(it);
            SyncArmourHealth();
            AddLog("You remove the " + it.Name + ".");
        }
    }

    void DropSelected()
    {
        if (inventoryPane != 0)
        {
            Item worn = equipped[bodySelected];
            if (worn == null) return;
            equipped[bodySelected] = null;
            SyncArmourHealth();
            AddFloorItem(worn, playerY * mapWidth + playerX);
            AddLog("You drop the " + worn.Name + ".");
            return;
        }
        if (inventorySelected >= inventory.Count) return;
        Item it = inventory[inventorySelected];
        inventory.RemoveAt(inventorySelected);
        if (inventorySelected >= inventory.Count && inventorySelected > 0) inventorySelected--;
        AddFloorItem(it, playerY * mapWidth + playerX);
        AddLog("You drop the " + it.Name + ".");
    }

    int ArmourTotal()
    {
        int a = 0;
        for (int i = 0; i < EquipSlots; i++) if (equipped[i] != null) a += equipped[i].Armour;
        return a;
    }

    int ArmourBonusHp()
    {
        return (ArmourTotal() + 3) / 4;
    }

    int EquippedArmour()
    {
        return ArmourTotal() / 16;
    }

    int EquippedDamageBonus()
    {
        int d = 0;
        for (int i = 0; i < EquipSlots; i++) if (equipped[i] != null && equipped[i].Weapon) d += equipped[i].Damage;
        return d;
    }

    int EquippedAccuracyBonus()
    {
        int a = 0;
        for (int i = 0; i < EquipSlots; i++) if (equipped[i] != null && equipped[i].Weapon) a += equipped[i].Accuracy;
        return a;
    }

    void SyncArmourHealth()
    {
        if (health == null) return;
        health.SetBonus(ArmourBonusHp());
    }

    void DrawInventoryPanel()
    {
        int viewH = height - HudHeight();
        int panelX = Mathf.Max(4, width / 24);
        int panelY = Mathf.Max(4, viewH / 24);
        int panelW = width - panelX * 2;
        int panelH = viewH - panelY * 2;

        int pad = Mathf.Max(20, Mathf.Min(panelW, panelH) / 14);
        int lineT = Mathf.Max(1, cell / 4);
        int scale = Mathf.Clamp(Mathf.RoundToInt(panelH / 420f), 1, 6);

        int lineH, textH, gap, contentY, div1Y, labelY, top, hintY, infoY, div2Y, bottom;
        int split, leftW, rightX, rightW, rightH, bodyS, bodyGap;
        while (true)
        {
            lineH = GlyphHeight * scale + Mathf.Max(2, scale);
            textH = GlyphHeight * scale;
            gap = Mathf.Max(6, scale * 3);
            contentY = panelY + pad;
            div1Y = contentY + textH + gap;
            labelY = div1Y + lineT + gap;
            top = labelY + lineH;
            hintY = panelY + panelH - pad - textH;
            infoY = hintY - lineH;
            div2Y = infoY - gap;
            bottom = div2Y - gap;
            split = panelX + panelW * 36 / 100;
            leftW = split - (panelX + pad);
            rightX = split + pad;
            rightW = panelX + panelW - pad - rightX;
            rightH = Mathf.Max(20, bottom - top);
            BodyMetrics(rightW, rightH, out bodyS, out bodyGap);

            int inner = bodyS - 2 * Mathf.Max(6, bodyS / 10);
            bool packFits = InventorySlots * lineH <= bottom - top;
            bool labelsFit = PixelTextWidth("FOOT L", scale) <= inner && GlyphHeight * scale <= inner;
            if ((packFits && labelsFit) || scale <= 1) break;
            scale--;
        }

        DrawPanelBox(panelX, panelY, panelW, panelH);

        int contentX = panelX + pad;
        int contentW = panelW - pad * 2;

        int titleX = panelX + (panelW - PixelTextWidth("INVENTORY", scale)) / 2;
        DrawPanelText("INVENTORY", titleX, contentY, scale, panelFrameColor);

        DrawPanelLine(contentX, div1Y, contentW);
        DrawPanelLine(contentX, div2Y, contentW);

        string hint = "ARROWS MOVE   E USE/EQUIP   D DROP   Q CLOSE";
        int hintX = panelX + (panelW - PixelTextWidth(hint, scale)) / 2;
        DrawPanelText(hint, hintX, hintY, scale, menuColor);

        DrawPack(contentX, top, scale, lineH, leftW, Mathf.Max(1, (bottom - top) / lineH));
        DrawBody(rightX, top, rightW, rightH, scale, bodyS, bodyGap);

        string info = SelectedInfo();
        DrawPanelText(info, contentX, infoY, scale, logoColor);
    }

    void BodyMetrics(int w, int h, out int s, out int gap)
    {
        int margin = Mathf.Max(10, Mathf.Min(w, h) / 30);
        int availW = Mathf.Max(12, w - margin * 2);
        int availH = Mathf.Max(12, h - margin * 2);
        const float gapRatio = 0.14f;
        float unitW = 5f + 4f * gapRatio;
        float unitH = 6f + 5f * gapRatio;
        s = Mathf.Max(8, Mathf.FloorToInt(Mathf.Min(availW / unitW, availH / unitH)));
        gap = Mathf.Max(2, Mathf.RoundToInt(s * gapRatio));
    }

    void DrawPanelLine(int x, int y, int w)
    {
        drawAlpha = 1f;
        drawZ = int.MaxValue;
        WriteRectPx(x, y, w, Mathf.Max(1, cell / 4), dividerColor);
    }

    void DrawPack(int x, int y, int scale, int lineH, int colW, int maxRows)
    {
        DrawPanelText("PACK " + inventory.Count + "/" + InventorySlots, x, y - lineH, scale, panelFrameColor);
        int rows = Mathf.Min(InventorySlots, maxRows);
        int start = 0;
        if (inventoryPane == 0 && inventorySelected >= rows) start = inventorySelected - rows + 1;

        if (inventoryPane == 0 && inventorySelected >= start && inventorySelected < start + rows)
        {
            int selK = inventorySelected - start;
            int selY = y + selK * lineH;
            int inset = Mathf.Max(1, scale / 2);
            drawAlpha = 1f;
            drawZ = int.MaxValue;
            WriteRectPx(x - Mathf.Max(3, scale), selY - inset, colW, lineH, selectionColor);
        }

        for (int k = 0; k < rows; k++)
        {
            int i = start + k;
            if (i >= InventorySlots) break;
            int ry = y + k * lineH;
            bool sel = inventoryPane == 0 && i == inventorySelected;
            string line;
            Color32 color;
            if (i < inventory.Count)
            {
                Item it = inventory[i];
                line = (sel ? "> " : "  ") + it.Glyph + " " + it.Name;
                color = sel ? logoColor : it.Color;
            }
            else
            {
                line = sel ? "> --" : "  --";
                color = sel ? logoColor : slotLabelColor;
            }
            DrawPanelText(line, x, ry, scale, color);
        }
    }

    void DrawBody(int x, int y, int w, int h, int scale, int s, int gap)
    {
        int lineH = GlyphHeight * scale + Mathf.Max(2, scale);
        int labelX = x + (w - PixelTextWidth("BODY", scale)) / 2;
        DrawPanelText("BODY", labelX, y - lineH, scale, panelFrameColor);

        float step = s + gap;
        float totalW = 5f * s + 4f * gap;
        float totalH = 6f * s + 5f * gap;
        float originX = x + Mathf.Round((w - totalW) * 0.5f);
        float originY = y + Mathf.Round((h - totalH) * 0.5f);
        float centerX = originX + totalW * 0.5f;

        for (int i = 0; i < EquipSlots; i++)
        {
            int bx = Mathf.RoundToInt(centerX + BodyCol[i] * step - s * 0.5f);
            int by = Mathf.RoundToInt(originY + BodyRow[i] * step);
            bool sel = inventoryPane == 1 && i == bodySelected;
            DrawSlotBox(bx, by, s, s, sel);

            Item it = equipped[i];
            string name = it != null && !string.IsNullOrEmpty(it.Short) ? it.Short : SlotNames[i];
            Color32 lc = sel ? logoColor : (it != null ? it.Color : slotLabelColor);
            int lw = PixelTextWidth(name, scale);
            int lh = GlyphHeight * scale;
            DrawPanelText(name, bx + (s - lw) / 2, by + (s - lh) / 2, scale, lc);
        }
    }

    void DrawSlotBox(int x0, int y0, int bw, int bh, bool selected)
    {
        int t = Mathf.Max(1, cell / 3);
        Color32 frame = selected ? logoColor : panelFrameColor;
        drawAlpha = 1f;
        drawZ = int.MaxValue;
        WriteRectPx(x0, y0, bw, bh, Color.black);
        if (selected)
        {
            WriteRectPx(x0 + t, y0 + t, bw - t * 2, bh - t * 2, selectionColor);
        }
        WriteRectPx(x0, y0, bw, t, frame);
        WriteRectPx(x0, y0 + bh - t, bw, t, frame);
        WriteRectPx(x0, y0, t, bh, frame);
        WriteRectPx(x0 + bw - t, y0, t, bh, frame);
    }

    string ItemStats(Item it)
    {
        if (it.Potion) return "HEAL " + it.Heal;
        if (it.Weapon) return "DMG +" + it.Damage + (it.Accuracy != 0 ? "  ACC " + (it.Accuracy > 0 ? "+" : "") + it.Accuracy : "");
        return "ARM +" + it.Armour;
    }

    string SelectedInfo()
    {
        if (inventoryPane == 0)
        {
            if (inventorySelected < inventory.Count)
            {
                Item it = inventory[inventorySelected];
                return it.Name + "  " + ItemStats(it);
            }
            return "EMPTY SLOT";
        }
        Item eq = equipped[bodySelected];
        if (eq == null) return SlotNames[bodySelected] + ": EMPTY";
        return SlotNames[bodySelected] + ": " + eq.Name + "  " + ItemStats(eq);
    }

    int PixelTextWidth(string s, int scale)
    {
        return Mathf.Max(1, s.Length * (GlyphWidth + 1) * scale - scale);
    }

    void DrawPanelBox(int x0, int y0, int w, int h)
    {
        drawAlpha = 1f;
        drawZ = int.MaxValue;
        int t = Mathf.Max(1, cell / 2);
        WriteRectPx(x0, y0, w, h, Color.black);
        WriteRectPx(x0, y0, w, t, panelFrameColor);
        WriteRectPx(x0, y0 + h - t, w, t, panelFrameColor);
        WriteRectPx(x0, y0, t, h, panelFrameColor);
        WriteRectPx(x0 + w - t, y0, t, h, panelFrameColor);
    }

    void DrawPanelText(string s, int x, int y, int scale, Color32 color)
    {
        drawAlpha = 1f;
        drawZ = int.MaxValue;
        for (int i = 0; i < s.Length; i++)
        {
            int glyph = FindGlyph(s[i]);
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

        string text = "HP " + health.Current + "/" + health.Max + "  ARMOR " + ArmourBonusHp();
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
