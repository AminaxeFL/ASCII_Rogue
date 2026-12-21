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

    public RectInt[] Rooms { get { return rooms; } }
    public int RoomCount { get { return roomCountPlaced; } }
    public bool[] Cells { get { return cells; } }
    public int Width { get { return width; } }
    public int Height { get { return height; } }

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
