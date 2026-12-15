using UnityEngine.EventSystems;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MahjongBoard : MonoBehaviour
{
    [Header("Tiles")]
    [SerializeField] private MahjongTile tilePrefab;
    [SerializeField] private Sprite[] faceSprites;         // нарезанные кости
    [SerializeField] private float tileWidth = 1f;
    [SerializeField] private float tileHeight = 1.3f;
    [SerializeField] private int faceCount = 28;           // последние 4 вида: 2 золотых и 2 голубых
    [SerializeField, Range(0f, 0.5f)] private float specialChance = 0.2f;

    [Header("Effects")]
    [SerializeField] private GameObject matchEffectPrefab; // необязательно

    public event Action<MahjongTile, MahjongTile> PairMatched;

    private readonly List<MahjongTile> tiles = new List<MahjongTile>();
    private MahjongTile selected;
    private CursorScript cursor;
    private bool busy;   // идёт анимация
    private Camera cam;
    private MahjongTile hoveredTile;
    private MahjongTile hintA, hintB;

    public int TilesLeft => tiles.Count;
    public bool InputEnabled { get; set; }
    public bool IsBusy => busy;

    private void Awake()
    {
        cursor = FindFirstObjectByType<CursorScript>();
        cam = Camera.main;

        // чтобы видов костей не оказалось больше, чем спрайтов
        if (faceSprites != null && faceSprites.Length >= 8)
            faceCount = Mathf.Min(faceCount, faceSprites.Length);

        BuildBoard();
    }

    // ---------- Построение ----------
    public void BuildBoard()
    {
        foreach (var t in tiles) if (t) Destroy(t.gameObject);
        tiles.Clear();
        selected = null;

        float cellX = tileWidth / 2f;
        float cellY = tileHeight / 2f;
        Vector2 center = new Vector2(7f, 5f);

        foreach (var p in CreateLayout())
        {
            var tile = Instantiate(tilePrefab, transform);
            Vector3 world = new Vector3((p.x - center.x) * cellX + p.z * 0.08f,
                                        (p.y - center.y) * cellY + p.z * 0.08f, 0f);
            tile.Init(p, world, p.z * 400 - p.y * 4, tileWidth, tileHeight);
            tile.Clicked += OnTileClicked;
            tile.HoverEnter += OnTileHoverEnter;
            tile.HoverExit += OnTileHoverExit;
            tiles.Add(tile);
        }

        while (!AssignSolvableFaces()) { }
        RefreshFree();
        StartCoroutine(IntroRoutine());
    }

    private List<Vector3Int> CreateLayout()
    {
        var list = new List<Vector3Int>();
        for (int i = 0; i < 8; i++) for (int j = 0; j < 6; j++) list.Add(new Vector3Int(2 * i, 2 * j, 0));
        for (int i = 0; i < 6; i++) for (int j = 0; j < 4; j++) list.Add(new Vector3Int(2 * i + 2, 2 * j + 2, 1));
        for (int i = 0; i < 4; i++) for (int j = 0; j < 2; j++) list.Add(new Vector3Int(2 * i + 4, 2 * j + 4, 2));
        return list;   // 80 костей = 40 пар
    }

    // Кости по очереди падают на стол
    private IEnumerator IntroRoutine()
    {
        busy = true;

        var order = new List<MahjongTile>(tiles);
        order.Sort((x, y) => x.GridPos.z != y.GridPos.z
            ? x.GridPos.z.CompareTo(y.GridPos.z)       // сначала нижний слой
            : y.GridPos.y.CompareTo(x.GridPos.y));     // потом сверху вниз

        float delay = 0f;
        foreach (var t in order)
        {
            StartCoroutine(t.PlayAppear(delay, 0.45f));
            delay += 0.015f;
        }

        yield return new WaitForSeconds(delay + 0.5f);
        busy = false;
    }

    // ---------- Виды костей ----------
    private int RollFace()
    {
        int normal = faceCount - 4;
        float r = UnityEngine.Random.value;
        if (r < specialChance * 0.5f) return normal + UnityEngine.Random.Range(0, 2);       // золотая
        if (r < specialChance) return normal + 2 + UnityEngine.Random.Range(0, 2);   // голубая
        return UnityEngine.Random.Range(0, normal);
    }

    private TileKind KindOf(int face)
    {
        int normal = faceCount - 4;
        if (face < normal) return TileKind.Normal;
        return face < normal + 2 ? TileKind.Bonus : TileKind.Penalty;
    }

    private Sprite SpriteFor(int face)
    {
        if (faceSprites == null || faceSprites.Length == 0) return null;
        return faceSprites[face % faceSprites.Length];
    }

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
            Sprite sprite = SpriteFor(face);
            free[a].SetFace(face, faceCount, kind, sprite);
            free[b].SetFace(face, faceCount, kind, sprite);
            remaining.Remove(free[a]);
            remaining.Remove(free[b]);
        }
        return true;
    }

    public bool ReshuffleRemaining()
    {
        ClearHint();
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


        // ---------- Наведение и клик ----------
    private void Update()
    {
        bool canPoint = InputEnabled && !busy && !IsPointerOverUI();
        MahjongTile under = canPoint ? TileUnderMouse() : null;

        if (under != hoveredTile)
        {
            if (hoveredTile != null) hoveredTile.SetHovered(false);
            hoveredTile = under;
            if (hoveredTile != null) hoveredTile.SetHovered(true);

            if (cursor != null)
            {
                if (hoveredTile == null) cursor.DefaultCursor();
                else if (hoveredTile.IsFree) cursor.OnPropCursor();
                else cursor.AttentionCursor();
            }
        }

        if (under != null && Input.GetMouseButtonDown(0))
            OnTileClicked(under);
    }

    // Из всех костей под мышью берём самую верхнюю
    private MahjongTile TileUnderMouse()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return null;

        Vector2 p = cam.ScreenToWorldPoint(Input.mousePosition);
        MahjongTile best = null;

        foreach (var t in tiles)
        {
            if (!t.Contains(p)) continue;
            if (best == null || t.GridPos.z > best.GridPos.z) best = t;
        }
        return best;
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    // ---------- Курсор ----------
    private void OnTileHoverEnter(MahjongTile t)
    {
        if (cursor == null || !InputEnabled || busy) return;
        if (t.IsFree) cursor.OnPropCursor(); else cursor.AttentionCursor();
    }

    private void OnTileHoverExit(MahjongTile t)
    {
        if (cursor != null) cursor.DefaultCursor();
    }

    // ---------- Ввод и совпадения ----------
    private void OnTileClicked(MahjongTile tile)
    {
        if (!InputEnabled || busy) return;
        if (!tile.IsFree)
        {
            if (cursor != null) cursor.AttentionCursor();
            return;
        }
        SelectOrMatch(tile);
    }

    // Публичный, им пользуются и боты
    public void SelectOrMatch(MahjongTile tile)
    {
        if (busy) return;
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

        var first = selected;
        selected = null;

        if (first.FaceId == tile.FaceId)
            StartCoroutine(MatchRoutine(first, tile));
        else
            StartCoroutine(MismatchRoutine(first, tile));
    }

    private IEnumerator MismatchRoutine(MahjongTile first, MahjongTile second)
    {
        busy = true;
        ClearHint();
        second.SetSelected(true);

        Coroutine c1 = StartCoroutine(first.PlayMismatch());
        Coroutine c2 = StartCoroutine(second.PlayMismatch());
        yield return c1;
        yield return c2;

        first.SetSelected(false);    // плавно опускаются
        second.SetSelected(false);
        yield return new WaitForSeconds(0.15f);
        busy = false;
        
        
    }

    private IEnumerator MatchRoutine(MahjongTile a, MahjongTile b)
    {
        busy = true;
        ClearHint();
        tiles.Remove(a);
        tiles.Remove(b);

        // 1. кости съезжаются в точку встречи и встают вплотную
        Vector3 mid = (a.transform.position + b.transform.position) / 2f + Vector3.up * 0.3f;
        Vector3 off = Vector3.right * (tileWidth * 0.52f);
        bool aLeft = a.transform.position.x <= b.transform.position.x;

        Coroutine c1 = StartCoroutine(a.MoveTo(aLeft ? mid - off : mid + off, 0.3f));
        Coroutine c2 = StartCoroutine(b.MoveTo(aLeft ? mid + off : mid - off, 0.3f));
        yield return c1;
        yield return c2;

        // 2. момент соединения: очки, звук и вспышка
        RefreshFree();
        PairMatched?.Invoke(a, b);
        if (matchEffectPrefab != null)
            Destroy(Instantiate(matchEffectPrefab, mid, Quaternion.identity), 2f);

        // 3. исчезновение
        Coroutine v1 = StartCoroutine(a.Vanish(0.25f));
        Coroutine v2 = StartCoroutine(b.Vanish(0.25f));
        yield return v1;
        yield return v2;

        Destroy(a.gameObject);
        Destroy(b.gameObject);
        if (cursor != null) cursor.DefaultCursor();
        busy = false;
    }

        // Подсвечивает две кости, из которых можно составить пару
    public bool ShowHint()
    {
        ClearHint();
        if (busy) return false;
        if (!TryFindPair(out MahjongTile a, out MahjongTile b)) return false;

        hintA = a;
        hintB = b;
        a.SetHint(true);
        b.SetHint(true);
        return true;
    }

    public void ClearHint()
    {
        if (hintA != null) hintA.SetHint(false);
        if (hintB != null) hintB.SetHint(false);
        hintA = hintB = null;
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