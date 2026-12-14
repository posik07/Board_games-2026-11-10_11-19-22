using System;
using System.Collections.Generic;
using UnityEngine;

public class MahjongBoard : MonoBehaviour
{
    [SerializeField] private MahjongTile tilePrefab;
    [SerializeField] private float tileSize = 1.2f;
    [SerializeField] private int faceCount = 20;      // видов костей (каждый встречается 4 раза)

    public event Action<MahjongTile, MahjongTile> PairMatched;
    public event Action NoPairsLeft;

    private readonly List<MahjongTile> tiles = new List<MahjongTile>();
    private MahjongTile selected;

    public int TilesLeft => tiles.Count;
    public bool InputEnabled { get; set; } = true;   // выключаем, когда ход бота или пауза

    private void Start() => BuildBoard();

    // ---------- Построение ----------
    public void BuildBoard()
    {
        foreach (var t in tiles) if (t) Destroy(t.gameObject);
        tiles.Clear();
        selected = null;

        List<Vector3Int> layout = CreateLayout();
        float cell = tileSize / 2f;
        Vector2 center = new Vector2(7f, 5f);   // центр сетки в половинках клетки

        foreach (var p in layout)
        {
            var tile = Instantiate(tilePrefab, transform);
            Vector3 world = new Vector3((p.x - center.x) * cell + p.z * 0.08f,
                                        (p.y - center.y) * cell + p.z * 0.08f, 0f);
            tile.Init(p, world, p.z * 100 - p.y);
            tile.Clicked += OnTileClicked;
            tiles.Add(tile);
        }

        // генерация делает расклад гарантированно решаемым
        while (!AssignSolvableFaces()) { }
        RefreshFree();
    }

    private List<Vector3Int> CreateLayout()
    {
        var list = new List<Vector3Int>();
        for (int i = 0; i < 8; i++) for (int j = 0; j < 6; j++) list.Add(new Vector3Int(2 * i, 2 * j, 0));
        for (int i = 0; i < 6; i++) for (int j = 0; j < 4; j++) list.Add(new Vector3Int(2 * i + 2, 2 * j + 2, 1));
        for (int i = 0; i < 4; i++) for (int j = 0; j < 2; j++) list.Add(new Vector3Int(2 * i + 4, 2 * j + 4, 2));
        return list;   // 48 + 24 + 8 = 80 костей = 40 пар
    }

    // Раздаём пары "с конца": убираем свободные кости попарно, значит, расклад всегда можно разобрать
    private bool AssignSolvableFaces()
    {
        var remaining = new List<MahjongTile>(tiles);
        int pair = 0;

        while (remaining.Count > 0)
        {
            var free = remaining.FindAll(t => IsFreeAmong(t, remaining));
            if (free.Count < 2) return false;

            int a = UnityEngine.Random.Range(0, free.Count);
            int b;
            do { b = UnityEngine.Random.Range(0, free.Count); } while (b == a);

            int face = pair % faceCount;
            free[a].SetFace(face, faceCount);
            free[b].SetFace(face, faceCount);
            remaining.Remove(free[a]);
            remaining.Remove(free[b]);
            pair++;
        }
        return true;
    }

    // ---------- Правила свободы кости ----------
    private bool IsFreeAmong(MahjongTile t, List<MahjongTile> others)
    {
        bool leftBlocked = false, rightBlocked = false;
        Vector3Int p = t.GridPos;

        foreach (var o in others)
        {
            if (o == t) continue;
            Vector3Int q = o.GridPos;
            int dx = q.x - p.x, dy = q.y - p.y;

            if (q.z == p.z + 1 && Mathf.Abs(dx) < 2 && Mathf.Abs(dy) < 2) return false;  // сверху
            if (q.z == p.z && Mathf.Abs(dy) < 2)
            {
                if (dx == -2) leftBlocked = true;
                if (dx == 2) rightBlocked = true;
            }
        }
        return !(leftBlocked && rightBlocked);
    }

    public void RefreshFree()
    {
        foreach (var t in tiles) t.SetFree(IsFreeAmong(t, tiles));
    }

    // ---------- Ввод и совпадения ----------
    private void OnTileClicked(MahjongTile tile)
    {
        if (!InputEnabled || !tile.IsFree) return;
        SelectOrMatch(tile);
    }

    public void SelectOrMatch(MahjongTile tile)   // публичный, чтобы мог пользоваться бот
    {
        if (selected == null)
        {
            selected = tile;
            tile.SetSelected(true);
            return;
        }

        if (selected == tile)
        {
            tile.SetSelected(false);
            selected = null;
            return;
        }

        if (selected.FaceId == tile.FaceId)
        {
            var first = selected;
            selected = null;
            RemovePair(first, tile);
        }
        else
        {
            selected.SetSelected(false);
            selected = tile;
            tile.SetSelected(true);
        }
    }

    private void RemovePair(MahjongTile a, MahjongTile b)
    {
        tiles.Remove(a);
        tiles.Remove(b);
        PairMatched?.Invoke(a, b);   // подписчик может проиграть эффекты до уничтожения
        Destroy(a.gameObject);
        Destroy(b.gameObject);
        RefreshFree();

        if (tiles.Count == 0) NoPairsLeft?.Invoke();
    }

    // Для бота и подсказки: ищем любую доступную пару
    public bool TryFindPair(out MahjongTile a, out MahjongTile b)
    {
        for (int i = 0; i < tiles.Count; i++)
        {
            if (!tiles[i].IsFree) continue;
            for (int j = i + 1; j < tiles.Count; j++)
                if (tiles[j].IsFree && tiles[j].FaceId == tiles[i].FaceId)
                {
                    a = tiles[i]; b = tiles[j];
                    return true;
                }
        }
        a = b = null;
        return false;
    }
}