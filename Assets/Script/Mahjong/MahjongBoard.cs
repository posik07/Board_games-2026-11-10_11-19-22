using System;
using System.Collections.Generic;
using UnityEngine;

public class MahjongBoard : MonoBehaviour
{
    [SerializeField] private MahjongTile tilePrefab;
    [SerializeField] private float tileSize = 1.2f;
    [SerializeField] private int faceCount = 20;   // последние 4 вида: 2 золотых и 2 голубых
    [SerializeField, Range(0f, 0.5f)] private float specialChance = 0.2f;

    public event Action<MahjongTile, MahjongTile> PairMatched;

    private readonly List<MahjongTile> tiles = new List<MahjongTile>();
    private MahjongTile selected;
    private CursorScript cursor;

    public int TilesLeft => tiles.Count;
    public bool InputEnabled { get; set; }   // включает и выключает MahjongGameManager

    private void Awake()
    {
        cursor = FindFirstObjectByType<CursorScript>();
        BuildBoard();
    }

    // ---------- Построение ----------
    public void BuildBoard()
    {
        foreach (var t in tiles) if (t) Destroy(t.gameObject);
        tiles.Clear();
        selected = null;

        float cell = tileSize / 2f;
        Vector2 center = new Vector2(7f, 5f);

        foreach (var p in CreateLayout())
        {
            var tile = Instantiate(tilePrefab, transform);
            Vector3 world = new Vector3((p.x - center.x) * cell + p.z * 0.08f,
                                        (p.y - center.y) * cell + p.z * 0.08f, 0f);
            tile.Init(p, world, p.z * 100 - p.y);
            tile.Clicked += OnTileClicked;
            tile.HoverEnter += OnTileHoverEnter;
            tile.HoverExit += OnTileHoverExit;
            tiles.Add(tile);
        }

        while (!AssignSolvableFaces()) { }
        RefreshFree();
    }

    private List<Vector3Int> CreateLayout()
    {
        var list = new List<Vector3Int>();
        for (int i = 0; i < 8; i++) for (int j = 0; j < 6; j++) list.Add(new Vector3Int(2 * i, 2 * j, 0));
        for (int i = 0; i < 6; i++) for (int j = 0; j < 4; j++) list.Add(new Vector3Int(2 * i + 2, 2 * j + 2, 1));
        for (int i = 0; i < 4; i++) for (int j = 0; j < 2; j++) list.Add(new Vector3Int(2 * i + 4, 2 * j + 4, 2));
        return list;   // 80 костей = 40 пар
    }

    // ---------- Виды костей ----------
    private int RollFace()
    {
        int normal = faceCount - 4;
        float r = UnityEngine.Random.value;
        if (r < specialChance * 0.5f) return normal + UnityEngine.Random.Range(0, 2);       // золотая
        if (r < specialChance)        return normal + 2 + UnityEngine.Random.Range(0, 2);   // голубая
        return UnityEngine.Random.Range(0, normal);
    }

    private TileKind KindOf(int face)
    {
        int normal = faceCount - 4;
        if (face < normal) return TileKind.Normal;
        return face < normal + 2 ? TileKind.Bonus : TileKind.Penalty;
    }

    // Раздаём пары с конца: расклад всегда можно разобрать
    private bool AssignSolvableFaces()
    {
        var remaining = new List<MahjongTile>(tiles);

        while (remaining.Count > 0)
        {
            var free = remaining.FindAll(t => IsFreeAmong(t, remaining));
            if (free.Count < 2) return false;

            int a = UnityEngine.Random.Range(0, free.Count);
            int b;
            do { b = UnityEngine.Random.Range(0, free.Count); } while (b == a);

            int face = RollFace();
            TileKind kind = KindOf(face);
            free[a].SetFace(face, faceCount, kind);
            free[b].SetFace(face, faceCount, kind);
            remaining.Remove(free[a]);
            remaining.Remove(free[b]);
        }
        return true;
    }

    // Перемешать оставшиеся кости, если ходов нет. false = перемешать не удалось (тупик)
    public bool ReshuffleRemaining()
    {
        if (selected != null) { selected.SetSelected(false); selected = null; }

        for (int i = 0; i < 200; i++)
        {
            if (AssignSolvableFaces()) { RefreshFree(); return true; }
        }
        RefreshFree();
        return false;
    }

    // ---------- Свободна ли кость ----------
    private bool IsFreeAmong(MahjongTile t, List<MahjongTile> others)
    {
        bool leftBlocked = false, rightBlocked = false;
        Vector3Int p = t.GridPos;

        foreach (var o in others)
        {
            if (o == t) continue;
            Vector3Int q = o.GridPos;
            int dx = q.x - p.x, dy = q.y - p.y;

            if (q.z == p.z + 1 && Mathf.Abs(dx) < 2 && Mathf.Abs(dy) < 2) return false;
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

    // ---------- Курсор ----------
    private void OnTileHoverEnter(MahjongTile t)
    {
        if (cursor == null || !InputEnabled) return;
        if (t.IsFree) cursor.OnPropCursor(); else cursor.AttentionCursor();
    }

    private void OnTileHoverExit(MahjongTile t)
    {
        if (cursor != null) cursor.DefaultCursor();
    }

    // ---------- Ввод и совпадения ----------
    private void OnTileClicked(MahjongTile tile)
    {
        if (!InputEnabled) return;
        if (!tile.IsFree)
        {
            if (cursor != null) cursor.AttentionCursor();
            return;
        }
        SelectOrMatch(tile);
    }

    // Публичный, чтобы им пользовались и боты
    public void SelectOrMatch(MahjongTile tile)
    {
        if (SoundEffectsScript.Instance != null) SoundEffectsScript.Instance.Click();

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
        PairMatched?.Invoke(a, b);
        Destroy(a.gameObject);
        Destroy(b.gameObject);
        RefreshFree();
        if (cursor != null) cursor.DefaultCursor();
    }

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