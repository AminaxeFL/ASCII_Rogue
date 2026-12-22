using UnityEngine;

public class Island
{
    public const byte PropTree = 1;
    public const byte PropPillar = 2;

    public float TreeDensity = 0.06f;

    public int Width { get; private set; }
    public int Height { get; private set; }
    public bool[] Cells { get; private set; }
    public byte[] Props { get; private set; }
    public bool[] Path { get; private set; }
    public int EntryX { get; private set; }
    public int EntryY { get; private set; }
    public int StartX { get; private set; }
    public int StartY { get; private set; }

    public void Restore(int width, int height, bool[] cells, byte[] props, bool[] path, int entryX, int entryY, int startX, int startY)
    {
        Width = width;
        Height = height;
        Cells = cells;
        Props = props;
        Path = path;
        EntryX = entryX;
        EntryY = entryY;
        StartX = startX;
        StartY = startY;
    }

    public void Generate(int width, int height)
    {
        Width = width;
        Height = height;
        Cells = new bool[width * height];
        Props = new byte[width * height];
        Path = new bool[width * height];

        float cx = (width - 1) * 0.5f;
        float cy = (height - 1) * 0.5f;
        float rx = width * 0.38f;
        float ry = height * 0.38f;

        float phase1 = Random.Range(0f, 6.283f);
        float phase2 = Random.Range(0f, 6.283f);
        float phase3 = Random.Range(0f, 6.283f);
        float noiseX = Random.Range(0f, 100f);
        float noiseY = Random.Range(0f, 100f);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float nx = (x - cx) / rx;
                float ny = (y - cy) / ry;
                float dist = Mathf.Sqrt(nx * nx + ny * ny);
                float angle = Mathf.Atan2(ny, nx);

                float wobble = 0.10f * Mathf.Sin(angle * 3f + phase1)
                             + 0.07f * Mathf.Sin(angle * 5f + phase2)
                             + 0.05f * Mathf.Sin(angle * 2f + phase3);
                float noise = Mathf.PerlinNoise(x * 0.18f + noiseX, y * 0.18f + noiseY) * 0.35f - 0.17f;

                if (dist < 0.5f || dist + noise - wobble < 0.92f)
                {
                    Cells[y * width + x] = true;
                }
            }
        }

        int centerX = Mathf.RoundToInt(cx);
        int centerY = Mathf.RoundToInt(cy);
        KeepConnected(width, height, centerX, centerY);

        FindEntry(width, height, centerX);
        FindStart(width, height, centerX, centerY);
        BuildEntrance(width, height);
        PlaceTrees(width, height);
    }

    void BuildEntrance(int width, int height)
    {
        int ex = EntryX;
        int ey = EntryY;

        for (int dy = 0; dy <= 2; dy++)
        {
            int y = ey + dy;
            if (y >= height) break;
            Cells[y * width + ex] = true;

            if (ex > 0)
            {
                int li = y * width + ex - 1;
                Cells[li] = false;
                Props[li] = PropPillar;
            }
            if (ex < width - 1)
            {
                int ri = y * width + ex + 1;
                Cells[ri] = false;
                Props[ri] = PropPillar;
            }
        }
    }

    void PlaceTrees(int width, int height)
    {
        bool[] reserved = new bool[width * height];
        int[] parent = new int[width * height];
        for (int i = 0; i < parent.Length; i++) parent[i] = -2;

        int[] queue = new int[width * height];
        int head = 0;
        int tail = 0;
        int start = StartY * width + StartX;
        int entry = EntryY * width + EntryX;

        parent[start] = -1;
        queue[tail++] = start;
        while (head < tail && parent[entry] == -2)
        {
            int i = queue[head++];
            int x = i % width;
            int y = i / width;

            if (x > 0 && Cells[i - 1] && parent[i - 1] == -2)
            {
                parent[i - 1] = i;
                queue[tail++] = i - 1;
            }
            if (x < width - 1 && Cells[i + 1] && parent[i + 1] == -2)
            {
                parent[i + 1] = i;
                queue[tail++] = i + 1;
            }
            if (y > 0 && Cells[i - width] && parent[i - width] == -2)
            {
                parent[i - width] = i;
                queue[tail++] = i - width;
            }
            if (y < height - 1 && Cells[i + width] && parent[i + width] == -2)
            {
                parent[i + width] = i;
                queue[tail++] = i + width;
            }
        }

        if (parent[entry] != -2)
        {
            int cur = entry;
            while (cur != -1)
            {
                reserved[cur] = true;
                Path[cur] = true;
                cur = parent[cur];
            }
        }

        for (int dy = -1; dy <= 3; dy++)
        {
            int y = EntryY + dy;
            if (y < 0 || y >= height) continue;
            for (int dx = -2; dx <= 2; dx++)
            {
                int x = EntryX + dx;
                if (x < 0 || x >= width) continue;
                reserved[y * width + x] = true;
            }
        }

        for (int dy = -2; dy <= 2; dy++)
        {
            int y = StartY + dy;
            if (y < 0 || y >= height) continue;
            for (int dx = -2; dx <= 2; dx++)
            {
                int x = StartX + dx;
                if (x < 0 || x >= width) continue;
                reserved[y * width + x] = true;
            }
        }

        for (int y = 2; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int i = y * width + x;
                if (!Cells[i] || reserved[i] || Props[i] != 0) continue;
                if (!Cells[(y - 1) * width + x]) continue;
                if (reserved[(y - 1) * width + x]) continue;
                if (reserved[(y - 2) * width + x]) continue;
                if (Random.value > TreeDensity) continue;

                Cells[i] = false;
                Props[i] = PropTree;
            }
        }
    }

    void KeepConnected(int width, int height, int startX, int startY)
    {
        bool[] keep = new bool[width * height];
        int[] queue = new int[width * height];
        int head = 0;
        int tail = 0;

        int start = startY * width + startX;
        if (!Cells[start]) return;

        keep[start] = true;
        queue[tail++] = start;
        while (head < tail)
        {
            int i = queue[head++];
            int x = i % width;
            int y = i / width;

            if (x > 0 && Cells[i - 1] && !keep[i - 1])
            {
                keep[i - 1] = true;
                queue[tail++] = i - 1;
            }
            if (x < width - 1 && Cells[i + 1] && !keep[i + 1])
            {
                keep[i + 1] = true;
                queue[tail++] = i + 1;
            }
            if (y > 0 && Cells[i - width] && !keep[i - width])
            {
                keep[i - width] = true;
                queue[tail++] = i - width;
            }
            if (y < height - 1 && Cells[i + width] && !keep[i + width])
            {
                keep[i + width] = true;
                queue[tail++] = i + width;
            }
        }

        Cells = keep;
    }

    void FindEntry(int width, int height, int centerX)
    {
        EntryX = centerX;
        EntryY = 0;
        for (int y = 0; y < height; y++)
        {
            int bestDist = int.MaxValue;
            int bestX = centerX;
            for (int x = 0; x < width; x++)
            {
                if (!Cells[y * width + x]) continue;
                int d = Mathf.Abs(x - centerX);
                if (d < bestDist)
                {
                    bestDist = d;
                    bestX = x;
                }
            }
            if (bestDist == int.MaxValue) continue;
            EntryX = bestX;
            EntryY = y;
            return;
        }
    }

    void FindStart(int width, int height, int centerX, int centerY)
    {
        StartX = centerX;
        StartY = centerY;
        for (int y = height - 1; y >= 0; y--)
        {
            int bestDist = int.MaxValue;
            int bestX = centerX;
            for (int x = 0; x < width; x++)
            {
                if (!Cells[y * width + x]) continue;
                int d = Mathf.Abs(x - centerX);
                if (d < bestDist)
                {
                    bestDist = d;
                    bestX = x;
                }
            }
            if (bestDist == int.MaxValue) continue;
            StartX = bestX;
            StartY = y;
            break;
        }

        if (StartX == EntryX && StartY == EntryY)
        {
            StartX = centerX;
            StartY = centerY;
        }
    }
}
