using System.Collections;
using TMPro;
using UnityEngine;

public enum TileKind { Normal, Bonus, Penalty }

public class MahjongTile : MonoBehaviour
{
    public const int BonusSteps = 3;     // золотая кость: прыжок вперёд
    public const int PenaltySteps = 2;   // голубая кость: шаги назад

    [SerializeField] private SpriteRenderer body;
    [SerializeField] private TMP_Text label;

    public Vector3Int GridPos { get; private set; }
    public int FaceId { get; private set; }
    public TileKind Kind { get; private set; }
    public bool IsFree { get; private set; }
    public bool IsSelected { get; private set; }

    public System.Action<MahjongTile> Clicked;
    public System.Action<MahjongTile> HoverEnter;
    public System.Action<MahjongTile> HoverExit;

    private BoxCollider2D col;
    private SpriteRenderer shadow, glow;
    private Vector3 shadowBase;
    private Color glowColor = Color.white;

    private Vector3 basePosition;
    private Vector3 fitScale = Vector3.one;
    private int baseOrder;
    private float width = 1f, height = 1.3f;

    private Color tint = Color.white;
    private Color flashColor = new Color(1f, 0.25f, 0.25f);
    private float flashAmount;
    private float alphaMul = 1f;

    private bool hovered;
    private bool hintActive;
    private readonly Color hintColor = new Color(0.55f, 1f, 0.55f);
    private bool animating;
    private bool useSprite;

    private void Awake()
    {
        col = GetComponent<BoxCollider2D>();
        shadow = CreateLayer("Shadow");
        glow = CreateLayer("Glow");
        glow.enabled = false;
    }

    private SpriteRenderer CreateLayer(string layerName)
    {
        var go = new GameObject(layerName);
        go.transform.SetParent(transform, false);
        return go.AddComponent<SpriteRenderer>();
    }

    public void Init(Vector3Int gridPos, Vector3 worldPos, int sortingOrder, float w, float h)
    {
        GridPos = gridPos;
        basePosition = worldPos;
        transform.position = worldPos;
        baseOrder = sortingOrder;
        width = w;
        height = h;
        ApplySorting(0);
    }

    // sprite == null: запасной вариант, цветной квадрат с номером
    public void SetFace(int faceId, int faceCount, TileKind kind, Sprite sprite)
    {
        FaceId = faceId;
        Kind = kind;
        useSprite = sprite != null;

        if (useSprite)
        {
            body.sprite = sprite;
            Vector2 size = sprite.bounds.size;
            fitScale = new Vector3(width / size.x, height / size.y, 1f);
            if (col != null) { col.size = size; col.offset = sprite.bounds.center; }

            label.fontSize = 4;
            label.fontStyle = FontStyles.Bold;
            label.transform.localPosition = new Vector3(sprite.bounds.extents.x * 0.5f,
                                                        sprite.bounds.extents.y * 0.6f, 0f);
        }
        else
        {
            fitScale = new Vector3(width, height, 1f);
            if (col != null) { col.size = Vector2.one; col.offset = Vector2.zero; }
            label.fontSize = 6;
            label.transform.localPosition = Vector3.zero;
        }

        // тень и свечение используют тот же спрайт
        Sprite s = body.sprite;
        shadow.sprite = s;
        glow.sprite = s;
        Vector2 sz = s != null ? (Vector2)s.bounds.size : Vector2.one;
        shadowBase = new Vector3(sz.x * 0.05f, -sz.y * 0.06f, 0f);
        shadow.transform.localPosition = shadowBase;
        glow.transform.localScale = new Vector3(1.16f, 1.12f, 1f);

        label.transform.localScale = new Vector3(1f / fitScale.x, 1f / fitScale.y, 1f);
        if (!animating) transform.localScale = fitScale;

        switch (kind)
        {
            case TileKind.Bonus:
                tint = new Color(1f, 0.93f, 0.7f);
                glowColor = new Color(1f, 0.8f, 0.2f);
                label.text = "+" + BonusSteps;
                break;
            case TileKind.Penalty:
                tint = new Color(0.82f, 0.92f, 1f);
                glowColor = new Color(0.4f, 0.75f, 1f);
                label.text = "-" + PenaltySteps;
                break;
            default:
                tint = useSprite ? Color.white : Color.HSVToRGB((float)faceId / faceCount, 0.45f, 1f);
                label.text = (faceId + 1).ToString();
                break;
        }

        glow.enabled = hintActive || kind != TileKind.Normal;
        label.color = Color.black;
        label.gameObject.SetActive(!useSprite || kind != TileKind.Normal);
        ApplySorting(0);
        Refresh();
    }

    public void SetFree(bool free) { IsFree = free; Refresh(); }
        public void SetHint(bool on)
    {
        hintActive = on;
        glow.enabled = on || Kind != TileKind.Normal;
    }

    public void SetSelected(bool selected)
    {
        IsSelected = selected;
        ApplySorting(selected ? 100 : 0);
        Refresh();
    }

    private void ApplySorting(int extra)
    {
        int o = baseOrder + extra;
        body.sortingOrder = o;
        shadow.sortingOrder = o - 1;
        glow.sortingOrder = o - 2;
        var mr = label.GetComponent<MeshRenderer>();
        if (mr != null) mr.sortingOrder = o + 1;
    }

    private void Refresh()
    {
        Color c = tint;
        if (!IsFree) c *= 0.6f;                              // заблокированные темнее
        if (IsSelected) c = Color.Lerp(c, Color.white, 0.25f);
        c = Color.Lerp(c, flashColor, flashAmount);
        c.a = alphaMul;
        body.color = c;

        shadow.color = new Color(0f, 0f, 0f, 0.35f * alphaMul);
        label.alpha = alphaMul;
    }

    // ---------- Плавное поднятие, тень и свечение ----------
    private void Update()
    {
                if (glow.enabled)
        {
            Color gc = hintActive ? hintColor : glowColor;
            float pulse = hintActive
                ? 0.7f + 0.3f * Mathf.Sin(Time.time * 6f)
                : 0.4f + 0.25f * Mathf.Sin(Time.time * 3f + GridPos.x * 0.5f);
            float a = pulse * alphaMul * ((IsFree || hintActive) ? 1f : 0.45f);
            glow.color = new Color(gc.r, gc.g, gc.b, a);
        }

        if (animating) return;

        float lift = IsSelected ? 0.22f
                   : hintActive ? 0.12f + 0.05f * Mathf.Sin(Time.time * 6f)
                   : (hovered && IsFree ? 0.08f : 0f);
        float scale = IsSelected ? 1.08f : (hovered && IsFree ? 1.03f : 1f);
        float k = 1f - Mathf.Exp(-12f * Time.deltaTime);

        transform.position = Vector3.Lerp(transform.position, basePosition + Vector3.up * lift, k);
        transform.localScale = Vector3.Lerp(transform.localScale, fitScale * scale, k);

        // чем выше кость, тем дальше от неё тень
        shadow.transform.localPosition = shadowBase * (1f + lift / 0.22f * 2f);
    }

    // ---------- Анимации ----------
    // Появление при старте: кость падает на стол
    public IEnumerator PlayAppear(float delay, float duration)
    {
        animating = true;
        alphaMul = 0f;
        Refresh();
        transform.localScale = Vector3.zero;
        Vector3 start = basePosition + Vector3.up * 3f;
        transform.position = start;

        float t = 0f;
        while (t < delay) { t += Time.deltaTime; yield return null; }

        t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duration);
            float e = 1f - Mathf.Pow(1f - k, 3f);
            transform.position = Vector3.Lerp(start, basePosition, e);
            transform.localScale = fitScale * Mathf.Lerp(0.6f, 1f, e);
            alphaMul = Mathf.Clamp01(k * 2.5f);
            Refresh();
            yield return null;
        }

        alphaMul = 1f;
        transform.position = basePosition;
        transform.localScale = fitScale;
        Refresh();
        animating = false;
    }

    // Не совпали: вздрагивание и красная вспышка
    public IEnumerator PlayMismatch()
    {
        animating = true;
        Vector3 start = transform.position;
        const float dur = 0.4f;
        float t = 0f;

        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / dur);
            float shake = Mathf.Sin(k * Mathf.PI * 6f) * (1f - k) * 0.08f;
            transform.position = start + Vector3.right * shake;
            flashAmount = Mathf.Sin(k * Mathf.PI) * 0.7f;
            Refresh();
            yield return null;
        }

        flashAmount = 0f;
        Refresh();
        animating = false;
    }

    // Совпали: плавный подъезд к точке встречи
    public IEnumerator MoveTo(Vector3 target, float duration)
    {
        animating = true;
        ApplySorting(2000);
        Vector3 from = transform.position;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / duration);
            transform.position = Vector3.Lerp(from, target, k);
            yield return null;
        }
        transform.position = target;
    }

    // Совпали: лёгкое увеличение и растворение
    public IEnumerator Vanish(float duration)
    {
        Vector3 s = transform.localScale;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duration);
            float scale = k < 0.3f ? Mathf.Lerp(1f, 1.25f, k / 0.3f)
                                   : Mathf.Lerp(1.25f, 0f, (k - 0.3f) / 0.7f);
            transform.localScale = s * scale;
            alphaMul = 1f - k;
            Refresh();
            yield return null;
        }
    }

       public void SetHovered(bool value) { hovered = value; }

    // Попадает ли точка в кость (считаем по исходной позиции, чтобы подъём не сбивал наведение)
    public bool Contains(Vector2 p)
    {
        return Mathf.Abs(p.x - basePosition.x) <= width * 0.5f &&
               Mathf.Abs(p.y - basePosition.y) <= height * 0.5f;
    }
}