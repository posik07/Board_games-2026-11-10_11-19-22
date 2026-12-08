using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// ---------------------------------------------------------------------------
// Ничего не нужно добавлять в сцену руками: GameBootstrap сам создаёт
// CircusGame + PauseMenu в сцене Circus и LeaderboardScene в сцене Leaderboard.
// CircusGame ЗАМЕНЯЕТ старые PlayerScript (спавн) и GameManager (ход игры):
// старые скрипты отключаются, чтобы они не мешали.
// Все ошибки и состояние игры показываются прямо на экране игры.
// ---------------------------------------------------------------------------
public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Circus")
        {
            if (Object.FindFirstObjectByType<CircusGame>() == null)
                new GameObject("CircusGame").AddComponent<CircusGame>();
            if (Object.FindFirstObjectByType<PauseMenu>() == null)
                new GameObject("PauseMenu").AddComponent<PauseMenu>();
        }
        else if (scene.name == "Leaderboard")
        {
            if (Object.FindFirstObjectByType<LeaderboardScene>() == null)
                new GameObject("LeaderboardScene").AddComponent<LeaderboardScene>();
        }
    }
}

public class CircusGame : MonoBehaviour
{
    public float stepTime = 0.35f;
    public float hopHeight = 0.25f;

    PlayerScript oldSpawner;
    BoardPath board;
    DiceRollScript dice;
    Rigidbody diceRb;
    TMP_Text infoText;
    TMP_Text rolledText;   // текст RolledNumber из Hierarchy

    readonly List<PlayerData> actors = new List<PlayerData>();
    readonly List<Transform> bodies = new List<Transform>();
    readonly List<float> footOffsets = new List<float>();   // расстояние от pivot персонажа до его ног
    readonly List<string> errors = new List<string>();

    string status = "Starting...";
    bool waitingThrow;
    float startTime;
    string diag = "";

    void Awake()
    {
        // отключаем старую логику, пока она не успела выполнить Start()
        oldSpawner = FindFirstObjectByType<PlayerScript>();
        if (oldSpawner != null) oldSpawner.enabled = false;

        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null) { infoText = gm.infoText; gm.enabled = false; }

        foreach (var s in FindObjectsByType<SideDetectorScript>(FindObjectsSortMode.None)) s.enabled = false;
        DebugOverlay dbg = FindFirstObjectByType<DebugOverlay>();
        if (dbg != null) dbg.enabled = false;
    }

    void OnEnable() { Application.logMessageReceived += OnLog; }
    void OnDisable() { Application.logMessageReceived -= OnLog; }

    void OnLog(string msg, string stack, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
        {
            errors.Add(msg);
            if (errors.Count > 4) errors.RemoveAt(0);
        }
    }

    void Start()
    {
        board = FindFirstObjectByType<BoardPath>();
        dice = FindFirstObjectByType<DiceRollScript>();

        if (oldSpawner == null || oldSpawner.playerPrefabs == null || oldSpawner.playerPrefabs.Length == 0)
        { status = "ERROR: PlayerScript / playerPrefabs not found in scene"; return; }
        if (board == null) { status = "ERROR: BoardPath not found in scene"; return; }
        if (dice == null) { status = "ERROR: DiceRollScript not found in scene"; return; }

        diceRb = dice.GetComponent<Rigidbody>();
        dice.canThrow = false;

        GameObject rn = GameObject.Find("RolledNumber");
        if (rn != null) rolledText = rn.GetComponentInChildren<TMP_Text>(true);
        if (rolledText == null) Debug.LogWarning("CircusGame: текст RolledNumber не найден в сцене");
        SetRolled("?");

        LoadPlayers();
        SpawnPlayers();

        if (actors.Count == 0) { status = "ERROR: no players were created (see red text)"; return; }

        StartCoroutine(GameLoop());
    }

    // ------------------------------------------------ игроки

    void LoadPlayers()
    {
        bool ok = GameSession.LoadPlayers();
        if (!ok || GameSession.players == null || GameSession.players.Count == 0)
        {
            diag = "no players from menu -> test players";
            GameSession.CreatePlayers("Player", 0, 4, oldSpawner.playerPrefabs.Length);
        }
        else diag = "players from menu: " + GameSession.players.Count;
    }

    void SpawnPlayers()
    {
        GameObject[] prefabs = oldSpawner.playerPrefabs;
        Camera cam = Camera.main != null ? Camera.main : FindFirstObjectByType<Camera>();
        float camY = cam != null ? cam.transform.eulerAngles.y : 0f;

        for (int i = 0; i < GameSession.players.Count; i++)
        {
            PlayerData data = GameSession.players[i];
            int idx = Mathf.Clamp(data.characterIndex, 0, prefabs.Length - 1);
            GameObject prefab = prefabs[idx];
            if (prefab == null) { Debug.LogError("CircusGame: prefab " + idx + " is empty"); continue; }

            try
            {
                int slot = actors.Count;
                GameObject go = Instantiate(prefab, board.GetPlayerPosition(data.tileIndex, slot),
                    Quaternion.Euler(0f, camY, 0f));
                go.name = data.name;

                foreach (TMP_Text t in go.GetComponentsInChildren<TMP_Text>(true))
                    t.text = data.name;

                FitAndSort(go);

                // ноги персонажа должны стоять на клетке, а не торчать из неё по пояс
                footOffsets.Add(ComputeFootOffset(go));
                go.transform.position = Pos(slot, data.tileIndex);

                actors.Add(data);
                bodies.Add(go.transform);
            }
            catch (System.Exception e)
            {
                Debug.LogError("CircusGame: cannot create " + data.name + ": " + e.Message);
            }
        }
        diag += " | spawned: " + actors.Count;
    }

    // Если персонаж слишком мелкий/огромный - подгоняем, чтобы он точно был виден
    void FitAndSort(GameObject go)
    {
        SpriteRenderer[] srs = go.GetComponentsInChildren<SpriteRenderer>(true);
        if (srs.Length == 0) return;

        Bounds b = srs[0].bounds;
        foreach (var s in srs) { b.Encapsulate(s.bounds); s.sortingOrder = Mathf.Max(s.sortingOrder, 10); }

        float h = b.size.y;
        if (h < 0.4f || h > 1.6f)
        {
            float k = 0.9f / Mathf.Max(h, 0.0001f);
            go.transform.localScale *= k;
            Debug.Log("CircusGame: resized " + go.name + " (height " + h + " -> 0.9)");
        }
    }

    // Только спрайты персонажа (без текста с именем): считаем, насколько pivot выше самой нижней точки спрайта
    float ComputeFootOffset(GameObject go)
    {
        SpriteRenderer[] srs = go.GetComponentsInChildren<SpriteRenderer>(true);
        if (srs.Length == 0) return 0f;
        float minY = float.MaxValue;
        foreach (var s in srs)
            if (s.sprite != null && s.enabled) minY = Mathf.Min(minY, s.bounds.min.y);
        if (minY == float.MaxValue) return 0f;
        return Mathf.Max(0f, go.transform.position.y - minY) + 0.02f;
    }

    // позиция персонажа на клетке: ноги на поверхности клетки
    Vector3 Pos(int slot, int tile)
    {
        Vector3 p = board.GetPlayerPosition(tile, slot);
        p.y = p.y - board.characterYOffset + (slot < footOffsets.Count ? footOffsets[slot] : board.characterYOffset);
        return p;
    }

    // ------------------------------------------------ ход игры

    IEnumerator GameLoop()
    {
        startTime = Time.time;
        int count = actors.Count;
        int current = 0;
        int last = board.TileCount - 1;

        while (true)
        {
            PlayerData data = actors[current];
            Transform tr = bodies[current];
            Animator anim = tr.GetComponentInChildren<Animator>();

            int roll = 0;
            yield return RollDice(data, r => roll = r);
            Show(data.name + " rolled " + roll);
            yield return new WaitForSeconds(0.6f);

            yield return Advance(current, tr, anim, data, roll);

            TileType type = board.GetTileType(data.tileIndex);
            if (type == TileType.Good)
            {
                data.goodHits++;
                Show(data.name + ": good tile! +" + board.goodBonus);
                PlaySfx("good");
                yield return new WaitForSeconds(0.6f);
                yield return Advance(current, tr, anim, data, board.goodBonus);
            }
            else if (type == TileType.Bad)
            {
                data.badHits++;
                Show(data.name + ": bad tile! -" + board.badPenalty);
                CharacterAnimation.Hurt(anim);
                PlaySfx("bad");
                yield return new WaitForSeconds(0.9f);
                int t2 = Mathf.Max(data.tileIndex - board.badPenalty, 0);
                yield return MoveTo(current, tr, anim, data.tileIndex, t2);
                data.tileIndex = t2;
            }

            if (data.tileIndex >= last)
            {
                yield return Win(data);
                yield break;
            }

            yield return new WaitForSeconds(0.4f);
            current = (current + 1) % count;
        }
    }

    // Движение вперёд на steps клеток. Если выпало больше, чем нужно до финиша,
    // персонаж доходит до финиша и отступает назад на разницу.
    IEnumerator Advance(int slot, Transform tr, Animator anim, PlayerData data, int steps)
    {
        int last = board.TileCount - 1;
        int dest = data.tileIndex + steps;

        if (dest <= last)
        {
            yield return MoveTo(slot, tr, anim, data.tileIndex, dest);
            data.tileIndex = dest;
            yield break;
        }

        int back = dest - last;
        int final = Mathf.Max(last - back, 0);

        yield return MoveTo(slot, tr, anim, data.tileIndex, last);
        data.tileIndex = last;
        Show(data.name + ": too many! going back " + back);
        yield return new WaitForSeconds(0.6f);
        yield return MoveTo(slot, tr, anim, last, final);
        data.tileIndex = final;
    }

    IEnumerator RollDice(PlayerData data, System.Action<int> result)
    {
        while (true)
        {
            dice.ResetDice();
            dice.diceFaceNumb = "?";
            dice.isLanded = false;
            dice.canThrow = true;
            SetRolled("?");
            int before = dice.rollCount;

            if (data.isHuman)
            {
                Show(data.name + ": throw the dice!  (click the dice or press THROW)");
                waitingThrow = true;
            }
            else
            {
                Show(data.name + " (bot) is throwing...");
                yield return new WaitForSeconds(1.2f);
                dice.Roll();
            }
            while (dice.rollCount == before) yield return null;
            waitingThrow = false;
            dice.canThrow = false;
            PlaySfx("dice");
            Show(data.name + ": rolling...");

            yield return new WaitForSeconds(0.4f);

            float timer = 0f, still = 0f;
            bool ok = false;
            while (timer < 8f)
            {
                if (dice.transform.position.y < board.surfaceY - 3f) break;   // упал со стола

                bool resting = diceRb.linearVelocity.sqrMagnitude < 0.0025f &&
                               diceRb.angularVelocity.sqrMagnitude < 0.0025f;
                if (resting) { still += Time.deltaTime; if (still >= 0.8f) { ok = true; break; } }
                else still = 0f;

                timer += Time.deltaTime;
                yield return null;
            }

            if (ok)
            {
                int value = LowestFace();
                dice.diceFaceNumb = value.ToString();
                dice.isLanded = true;           // RolledNumberScript покажет число
                SetRolled(value.ToString());
                Debug.Log("CircusGame: dice = " + value);
                result(value);
                yield break;
            }

            Show("Dice fell off, throw again!");
            yield return new WaitForSeconds(1.2f);
        }
    }

    // грань, которая лежит ниже всех (так же выбирал старый SideDetector)
    int LowestFace()
    {
        int best = -1;
        float lowest = float.MaxValue;
        foreach (Transform c in dice.transform)
        {
            if (int.TryParse(c.name, out int n) && n >= 1 && n <= 6 && c.position.y < lowest)
            {
                lowest = c.position.y;
                best = n;
            }
        }
        if (best < 0)
        {
            Debug.LogWarning("CircusGame: у кубика нет дочерних граней 1-6, число выбрано случайно");
            best = Random.Range(1, 7);
        }
        return best;
    }

    IEnumerator MoveTo(int slot, Transform tr, Animator anim, int from, int to)
    {
        if (from == to) yield break;
        CharacterAnimation.SetWalking(anim, true);

        int dir = to > from ? 1 : -1;
        for (int tile = from; tile != to; tile += dir)
        {
            Vector3 a = Pos(slot, tile);
            Vector3 b = Pos(slot, tile + dir);
            for (float t = 0f; t < 1f; t += Time.deltaTime / stepTime)
            {
                Vector3 p = Vector3.Lerp(a, b, t);
                p.y += Mathf.Sin(t * Mathf.PI) * hopHeight;
                tr.position = p;
                yield return null;
            }
            tr.position = b;
        }
        CharacterAnimation.SetWalking(anim, false);
    }

    IEnumerator Win(PlayerData winner)
    {
        GameSession.winnerName = winner.name;
        GameSession.playTime = Time.time - startTime;
        LeaderboardData.SaveGame(actors, winner, GameSession.playTime);

        Show(winner.name + " wins!");
        PlaySfx("win");
        yield return new WaitForSecondsRealtime(3f);

        SceneChangerScript changer = FindFirstObjectByType<SceneChangerScript>();
        if (changer != null) changer.GoToLeaderBoard();
        else SceneManager.LoadScene("Leaderboard");
    }

    // Звуки лежат в Assets/Resources/Sounds/: dice, good, bad, win (любой формат: wav, mp3, ogg)
    void PlaySfx(string clipName)
    {
        AudioClip c = Resources.Load<AudioClip>("Sounds/" + clipName);
        if (c == null)
        {
            Debug.LogWarning("CircusGame: нет звука Assets/Resources/Sounds/" + clipName);
            return;
        }

        SoundEffectsScript fx = SoundEffectsScript.Instance;
        if (fx != null && fx.effectsSource != null)
            fx.effectsSource.PlayOneShot(c);     // громкость берётся из настроек
        else
        {
            Camera cam = Camera.main;
            if (cam != null) AudioSource.PlayClipAtPoint(c, cam.transform.position);
        }
    }

    void SetRolled(string v)
    {
        if (rolledText != null) rolledText.text = v;
    }

    void Show(string msg)
    {
        status = msg;
        if (infoText != null) infoText.text = msg;
    }

    // ------------------------------------------------ экран: статус, кнопка броска, ошибки

    GUIStyle big, small, errStyle;

    void OnGUI()
    {
        if (big == null)
        {
            big = new GUIStyle(GUI.skin.label) { fontSize = 34, alignment = TextAnchor.UpperCenter, fontStyle = FontStyle.Bold };
            big.normal.textColor = Color.white;
            small = new GUIStyle(GUI.skin.label) { fontSize = 18 };
            small.normal.textColor = Color.yellow;
            errStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, wordWrap = true };
            errStyle.normal.textColor = new Color(1f, 0.35f, 0.35f);
        }

        float k = Screen.height / 1080f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
        float w = Screen.width / k;
        float h = Screen.height / k;

        // статус вверху
        if (infoText == null) GUI.Label(new Rect(0, 20, w, 60), status, big);   // запасной вариант, если TurnText не назначен

        // кнопка броска (работает, даже если клик по кубику не срабатывает)
        if (waitingThrow && Time.timeScale > 0f)
        {
            if (GUI.Button(new Rect(w / 2 - 130, h - 120, 260, 80), "THROW DICE"))
                dice.Roll();
        }

        // маленькая диагностика + ошибки (чтобы видеть, что не так)
        GUI.Label(new Rect(10, h - 70, 900, 30), diag, small);
        float y = 80;
        foreach (string e in errors)
        {
            GUI.Label(new Rect(10, y, w * 0.6f, 60), "ERROR: " + e, errStyle);
            y += 50;
        }
    }
}