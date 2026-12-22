using UnityEngine;

public class Dungeon : MonoBehaviour
{
    [SerializeField] int width = 80;
    [SerializeField] int height = 45;
    [SerializeField] int roomCount = 10;
    [SerializeField] int minRoom = 5;
    [SerializeField] int maxRoom = 11;
    [SerializeField] int tries = 140;
    [SerializeField] int spacing = 2;

    RectInt[] rooms;
    bool[] cells;
    int roomCountPlaced;
    int entryX;
    int entryY;
    int exitX;
    int exitY;

    public RectInt[] Rooms { get { return rooms; } }
    public int RoomCount { get { return roomCountPlaced; } }
    public bool[] Cells { get { return cells; } }
    public int Width { get { return width; } }
    public int Height { get { return height; } }
    public int EntryX { get { return entryX; } }
    public int EntryY { get { return entryY; } }
    public int ExitX { get { return exitX; } }
    public int ExitY { get { return exitY; } }

    public void GenerateCave()
    {
        int total = width * height;
        bool[] map = null;
        int bestFloor = 0;
        int[] queue = new int[total];
        int[] label = new int[total];

        for (int attempt = 0; attempt < 20; attempt++)
        {
            bool[] a = new bool[total];
            bool[] b = new bool[total];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int i = y * width + x;
                    if (x == 0 || y == 0 || x == width - 1 || y == height - 1) a[i] = false;
                    else a[i] = Random.value > 0.55f;
                }
            }

            for (int step = 0; step < 5; step++)
            {
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        int i = y * width + x;
                        if (x == 0 || y == 0 || x == width - 1 || y == height - 1)
                        {
                            b[i] = false;
                            continue;
                        }
                        int walls = 0;
                        for (int oy = -1; oy <= 1; oy++)
                        {
                            for (int ox = -1; ox <= 1; ox++)
                            {
                                if (ox == 0 && oy == 0) continue;
                                if (!a[(y + oy) * width + x + ox]) walls++;
                            }
                        }
                        b[i] = walls < 5;
                    }
                }
                bool[] tmp = a;
                a = b;
                b = tmp;
            }

            for (int i = 0; i < total; i++) label[i] = 0;
            int labelId = 0;
            int bestLabel = 0;
            int bestSize = 0;
            for (int start = 0; start < total; start++)
            {
                if (!a[start] || label[start] != 0) continue;
                labelId++;
                int head = 0;
                int tail = 0;
                queue[tail++] = start;
                label[start] = labelId;
                while (head < tail)
                {
                    int i = queue[head++];
                    int x = i % width;
                    int y = i / width;
                    if (x > 0 && a[i - 1] && label[i - 1] == 0) { label[i - 1] = labelId; queue[tail++] = i - 1; }
                    if (x < width - 1 && a[i + 1] && label[i + 1] == 0) { label[i + 1] = labelId; queue[tail++] = i + 1; }
                    if (y > 0 && a[i - width] && label[i - width] == 0) { label[i - width] = labelId; queue[tail++] = i - width; }
                    if (y < height - 1 && a[i + width] && label[i + width] == 0) { label[i + width] = labelId; queue[tail++] = i + width; }
                }
                if (tail > bestSize)
                {
                    bestSize = tail;
                    bestLabel = labelId;
                }
            }

            for (int i = 0; i < total; i++)
            {
                if (label[i] != bestLabel) a[i] = false;
            }

            map = a;
            bestFloor = bestSize;
            if (bestSize >= total / 4) break;
        }

        cells = map;
        rooms = new RectInt[0];
        roomCountPlaced = 0;

        int entry = -1;
        for (int guard = 0; guard < total * 4 && entry < 0; guard++)
        {
            int i = Random.Range(0, total);
            if (cells[i]) entry = i;
        }
        if (entry < 0)
        {
            for (int i = 0; i < total; i++) if (cells[i]) { entry = i; break; }
        }
        if (entry < 0) entry = (height / 2) * width + width / 2;

        entryX = entry % width;
        entryY = entry / width;

        int[] dist = new int[total];
        for (int i = 0; i < total; i++) dist[i] = -1;
        int head2 = 0;
        int tail2 = 0;
        queue[tail2++] = entry;
        dist[entry] = 0;
        int far = entry;
        while (head2 < tail2)
        {
            int i = queue[head2++];
            if (dist[i] > dist[far]) far = i;
            int x = i % width;
            int y = i / width;
            if (x > 0 && cells[i - 1] && dist[i - 1] < 0) { dist[i - 1] = dist[i] + 1; queue[tail2++] = i - 1; }
            if (x < width - 1 && cells[i + 1] && dist[i + 1] < 0) { dist[i + 1] = dist[i] + 1; queue[tail2++] = i + 1; }
            if (y > 0 && cells[i - width] && dist[i - width] < 0) { dist[i - width] = dist[i] + 1; queue[tail2++] = i - width; }
            if (y < height - 1 && cells[i + width] && dist[i + width] < 0) { dist[i + width] = dist[i] + 1; queue[tail2++] = i + width; }
        }
        exitX = far % width;
        exitY = far / width;
    }

    public void GenerateMaze()
    {
        int total = width * height;
        cells = new bool[total];
        rooms = new RectInt[0];
        roomCountPlaced = 0;

        int cw = (width - 1) / 2;
        int ch = (height - 1) / 2;
        bool[] visited = new bool[cw * ch];
        int[] stackX = new int[cw * ch];
        int[] stackY = new int[cw * ch];
        int[] dx = { 1, -1, 0, 0 };
        int[] dy = { 0, 0, 1, -1 };

        int startX = Random.value < 0.5f ? 0 : cw - 1;
        int startY = Random.value < 0.5f ? 0 : ch - 1;
        int top = 0;
        stackX[top] = startX;
        stackY[top] = startY;
        top++;
        visited[startY * cw + startX] = true;
        cells[(1 + 2 * startY) * width + 1 + 2 * startX] = true;

        int[] order = new int[4];
        while (top > 0)
        {
            int x = stackX[top - 1];
            int y = stackY[top - 1];
            order[0] = 0;
            order[1] = 1;
            order[2] = 2;
            order[3] = 3;
            for (int k = 0; k < 4; k++)
            {
                int j = Random.Range(k, 4);
                int tmp = order[k];
                order[k] = order[j];
                order[j] = tmp;
            }

            bool moved = false;
            for (int k = 0; k < 4; k++)
            {
                int d = order[k];
                int nx = x + dx[d];
                int ny = y + dy[d];
                if (nx < 0 || ny < 0 || nx >= cw || ny >= ch) continue;
                if (visited[ny * cw + nx]) continue;
                visited[ny * cw + nx] = true;
                cells[(1 + 2 * y + dy[d]) * width + 1 + 2 * x + dx[d]] = true;
                cells[(1 + 2 * ny) * width + 1 + 2 * nx] = true;
                stackX[top] = nx;
                stackY[top] = ny;
                top++;
                moved = true;
                break;
            }
            if (!moved) top--;
        }

        entryX = 1 + 2 * startX;
        entryY = 1 + 2 * startY;

        int[] dist = new int[total];
        int[] queue = new int[total];
        for (int i = 0; i < total; i++) dist[i] = -1;
        int entry = entryY * width + entryX;
        int head = 0;
        int tail = 0;
        queue[tail++] = entry;
        dist[entry] = 0;
        int far = entry;
        while (head < tail)
        {
            int i = queue[head++];
            if (dist[i] > dist[far]) far = i;
            int x = i % width;
            int y = i / width;
            if (x > 0 && cells[i - 1] && dist[i - 1] < 0) { dist[i - 1] = dist[i] + 1; queue[tail++] = i - 1; }
            if (x < width - 1 && cells[i + 1] && dist[i + 1] < 0) { dist[i + 1] = dist[i] + 1; queue[tail++] = i + 1; }
            if (y > 0 && cells[i - width] && dist[i - width] < 0) { dist[i - width] = dist[i] + 1; queue[tail++] = i - width; }
            if (y < height - 1 && cells[i + width] && dist[i + width] < 0) { dist[i + width] = dist[i] + 1; queue[tail++] = i + width; }
        }
        exitX = far % width;
        exitY = far / width;
    }

    public void Generate()
    {
        cells = new bool[width * height];
        rooms = new RectInt[roomCount];
        roomCountPlaced = 0;

        int attempt = 0;
        while (roomCountPlaced < roomCount && attempt < tries)
        {
            attempt++;
            int rw = Random.Range(minRoom, maxRoom + 1);
            int rh = Random.Range(minRoom, maxRoom + 1);
            if (rw > width - 2 || rh > height - 2) continue;

            int x = Random.Range(1, width - rw);
            int y = Random.Range(1, height - rh);
            bool overlap = false;
            for (int i = 0; i < roomCountPlaced; i++)
            {
                RectInt o = rooms[i];
                if (x < o.xMax + spacing && x + rw + spacing > o.xMin &&
                    y < o.yMax + spacing && y + rh + spacing > o.yMin)
                {
                    overlap = true;
                    break;
                }
            }
            if (overlap) continue;

            rooms[roomCountPlaced] = new RectInt(x, y, rw, rh);
            roomCountPlaced++;
            for (int cy = y; cy < y + rh; cy++)
            {
                for (int cx = x; cx < x + rw; cx++)
                {
                    cells[cy * width + cx] = true;
                }
            }
        }

        for (int i = 1; i < roomCountPlaced; i++)
        {
            RectInt a = rooms[i - 1];
            RectInt b = rooms[i];
            int ax = a.x + a.width / 2;
            int ay = a.y + a.height / 2;
            int bx = b.x + b.width / 2;
            int by = b.y + b.height / 2;

            if (i % 2 == 0)
            {
                CarveH(ax, bx, ay);
                CarveV(ay, by, bx);
            }
            else
            {
                CarveV(ay, by, ax);
                CarveH(ax, bx, by);
            }
        }
    }

    void CarveH(int x0, int x1, int y)
    {
        int from = Mathf.Min(x0, x1);
        int to = Mathf.Max(x0, x1);
        for (int x = from; x <= to; x++) cells[y * width + x] = true;
    }

    void CarveV(int y0, int y1, int x)
    {
        int from = Mathf.Min(y0, y1);
        int to = Mathf.Max(y0, y1);
        for (int y = from; y <= to; y++) cells[y * width + x] = true;
    }
}
