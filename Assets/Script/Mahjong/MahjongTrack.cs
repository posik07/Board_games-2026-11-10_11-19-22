using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MahjongTrack : MonoBehaviour
{
    [Header("Characters (same order as in Circus / character selection)")]
    [SerializeField] private GameObject[] characterPrefabs;
    [SerializeField] private float characterScale = 1f;
    [SerializeField] private bool prefabsFaceRight = true;

    [Header("Track")]
    [SerializeField] private bool autoWidth = true;
    [SerializeField] private float trackWidth = 14f;
    [SerializeField] private float bottomMargin = 1.1f;
    [SerializeField] private float laneSpacing = 0.2f;
    [SerializeField] private int maxScore = 200;          // столько очков = конец дорожки
    [SerializeField] private float walkSpeed = 3.5f;
    [SerializeField] private float hopHeight = 0.9f;
    [SerializeField] private float labelHeight = 1.5f;
    [SerializeField] private float labelGap = 0.1f;   // зазор между головой героя и именем

    [Header("Animator parameter names (empty = not used)")]
    [SerializeField] private string idleParam = "Idle";
    [SerializeField] private string walkParam = "Walk";
    [SerializeField] private string jumpParam = "Jump";
    [SerializeField] private string hurtParam = "Hurt";

    private class Pawn
    {
        public Transform root, model;
        public Animator anim;
        public TMP_Text label;
        public float baseY, highlight;
        public bool active;
        public Coroutine move;
    }

    private readonly List<Pawn> pawns = new List<Pawn>();
    private float startX, width;
    private static readonly Color Gold = new Color(1f, 0.85f, 0.25f);

    // ---------------------------------------------------------- Создание
    public void Setup(List<PlayerData> players)
    {
        Clear();

        if (characterPrefabs == null || characterPrefabs.Length == 0)
        {
            Debug.LogError("MahjongTrack: Character Prefabs is empty!");
            return;
        }

        Camera cam = Camera.main;
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        width = autoWidth ? halfW * 2f * 0.78f : trackWidth;
        startX = cam.transform.position.x - width / 2f;
        float y = cam.transform.position.y - halfH + bottomMargin;

        DrawLine(y - 0.05f);

        for (int i = 0; i < players.Count; i++)
        {
            PlayerData data = players[i];
            GameObject prefab = characterPrefabs[Mathf.Clamp(data.characterIndex, 0, characterPrefabs.Length - 1)];
            int order = 300 + (players.Count - i) * 20;   // первый игрок рисуется поверх остальных

            var p = new Pawn();
            p.baseY = y + i * laneSpacing;

            p.root = new GameObject("Pawn_" + data.name).transform;
            p.root.SetParent(transform, false);
            p.root.position = new Vector3(startX, p.baseY, 0f);

            GameObject model = Instantiate(prefab, p.root);
            // у префаба героя есть своя надпись "NAME" (для Circus): на дорожке прячем её
            foreach (var oldText in model.GetComponentsInChildren<TMP_Text>(true))
                oldText.enabled = false;
            model.transform.localPosition = Vector3.zero;
            Vector3 s = prefab.transform.localScale * characterScale;
            if (!prefabsFaceRight) s.x = -s.x;
            model.transform.localScale = s;
            p.model = model.transform;
            p.anim = model.GetComponentInChildren<Animator>();

            foreach (var sr in model.GetComponentsInChildren<SpriteRenderer>())
                sr.sortingOrder += order;

            var labelObj = new GameObject("Name");
            labelObj.transform.SetParent(p.root, false);
            // высота героя измеряется по его спрайтам, и имя встаёт над головой
            float top = 0f;
            foreach (var sr in model.GetComponentsInChildren<SpriteRenderer>())
                top = Mathf.Max(top, sr.bounds.max.y - p.root.position.y);
            if (top <= 0.01f) top = labelHeight * characterScale;   // запасной вариант, если спрайтов нет
            labelObj.transform.localPosition = new Vector3(0f, top + labelGap, 0f);
            var t = labelObj.AddComponent<TextMeshPro>();
            t.text = data.name;
            t.fontSize = 3f;
            t.fontStyle = FontStyles.Bold;
            t.alignment = TextAlignmentOptions.Center;
            t.color = Color.white;
            t.GetComponent<MeshRenderer>().sortingOrder = 900;
            p.label = t;

            SetAnim(p.anim, idleParam, true);
            pawns.Add(p);
        }
    }

    private void Clear()
    {
        foreach (var p in pawns) if (p.root != null) Destroy(p.root.gameObject);
        pawns.Clear();
    }

    private void DrawLine(float y)
    {
        var go = new GameObject("TrackLine");
        go.transform.SetParent(transform, false);
        var lr = go.AddComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.positionCount = 2;
        lr.SetPosition(0, new Vector3(startX - 0.4f, y, 0f));
        lr.SetPosition(1, new Vector3(startX + width + 0.4f, y, 0f));
        lr.startWidth = lr.endWidth = 0.08f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = lr.endColor = new Color(1f, 0.85f, 0.25f, 0.8f);
        lr.sortingOrder = 250;
    }

    // ---------------------------------------------------------- Публичные методы
    public void SetActivePlayer(int index)
    {
        for (int i = 0; i < pawns.Count; i++) pawns[i].active = (i == index);
    }

    public void OnScoreChanged(int index, int newScore, TileKind kind)
    {
        if (index < 0 || index >= pawns.Count) return;
        Pawn p = pawns[index];

        float targetX = startX + width * Mathf.Clamp01((float)newScore / maxScore);
        if (p.move != null) StopCoroutine(p.move);
        p.move = StartCoroutine(MoveRoutine(p, targetX, kind));
    }

    public void Celebrate(int index)
    {
        if (index < 0 || index >= pawns.Count) return;
        StartCoroutine(CelebrateRoutine(pawns[index]));
    }

    // ---------------------------------------------------------- Анимации
    private void Update()
    {
        foreach (var p in pawns)
        {
            p.highlight = Mathf.MoveTowards(p.highlight, p.active ? 1f : 0f, Time.deltaTime * 5f);
            p.root.localScale = Vector3.one * Mathf.Lerp(1f, 1.15f, p.highlight);
            p.label.color = Color.Lerp(Color.white, Gold, p.highlight);
        }
    }

    private IEnumerator MoveRoutine(Pawn p, float targetX, TileKind kind)
    {
        float fromX = p.root.position.x;
        float dx = targetX - fromX;
        bool hop = kind == TileKind.Bonus;

        // голубая кость: сначала вздрагивание
        if (kind == TileKind.Penalty)
        {
            StartCoroutine(Pulse(p.anim, hurtParam, 0.6f));
            yield return new WaitForSeconds(0.5f);
        }

        if (Mathf.Abs(dx) > 0.01f)
        {
            SetAnim(p.anim, idleParam, false);
            SetAnim(p.anim, walkParam, true);
            if (hop) StartCoroutine(Pulse(p.anim, jumpParam, 0.5f));

            float speed = hop ? walkSpeed * 1.6f : walkSpeed;
            float dur = Mathf.Max(0.4f, Mathf.Abs(dx) / speed);
            float t = 0f;

            while (t < dur)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / dur);
                float x = Mathf.Lerp(fromX, targetX, Mathf.SmoothStep(0f, 1f, k));
                float y = p.baseY + (hop ? Mathf.Sin(k * Mathf.PI) * hopHeight : 0f);
                p.root.position = new Vector3(x, y, p.root.position.z);
                yield return null;
            }
        }

        p.root.position = new Vector3(targetX, p.baseY, p.root.position.z);
        SetAnim(p.anim, walkParam, false);
        SetAnim(p.anim, idleParam, true);
        p.move = null;
    }

    private IEnumerator CelebrateRoutine(Pawn p)
    {
        while (p.move != null) yield return null;   // ждём, пока дойдёт до места

        for (int n = 0; n < 5; n++)
        {
            StartCoroutine(Pulse(p.anim, jumpParam, 0.5f));
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.deltaTime;
                float y = p.baseY + Mathf.Sin(t / 0.5f * Mathf.PI) * hopHeight;
                p.root.position = new Vector3(p.root.position.x, y, p.root.position.z);
                yield return null;
            }
        }
        p.root.position = new Vector3(p.root.position.x, p.baseY, p.root.position.z);
    }

    // ---------------------------------------------------------- Animator
    // Работает с Bool, Trigger, Float и Int; если параметра нет, ничего не делает
    private static AnimatorControllerParameter Find(Animator a, string name)
    {
        if (a == null || a.runtimeAnimatorController == null || string.IsNullOrEmpty(name)) return null;
        foreach (var prm in a.parameters)
            if (prm.name == name) return prm;
        return null;
    }

    private static void SetAnim(Animator a, string name, bool on)
    {
        var prm = Find(a, name);
        if (prm == null) return;

        switch (prm.type)
        {
            case AnimatorControllerParameterType.Bool: a.SetBool(name, on); break;
            case AnimatorControllerParameterType.Trigger: if (on) a.SetTrigger(name); else a.ResetTrigger(name); break;
            case AnimatorControllerParameterType.Float: a.SetFloat(name, on ? 1f : 0f); break;
            case AnimatorControllerParameterType.Int: a.SetInteger(name, on ? 1 : 0); break;
        }
    }

    // Короткое включение параметра (для прыжка и удара)
    private static IEnumerator Pulse(Animator a, string name, float seconds)
    {
        var prm = Find(a, name);
        if (prm == null) yield break;

        SetAnim(a, name, true);
        if (prm.type == AnimatorControllerParameterType.Trigger) yield break;

        yield return new WaitForSeconds(seconds);
        SetAnim(a, name, false);
    }
}