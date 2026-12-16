using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MahjongGameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MahjongBoard board;
    [SerializeField] private PauseMenu pauseMenu;
    [SerializeField] private TMP_FontAsset font;          // необязательно
    [SerializeField] private MahjongTrack track;

    [Header("Rules")]
    [SerializeField] private int pairPoints = 10;
    [SerializeField] private int bonusPoints = 30;
    [SerializeField] private int penaltyPoints = 15;        // шагов до победы
    [SerializeField] private float botThinkTime = 1.0f;
    [SerializeField] private float turnDelay = 0.8f;
    [SerializeField] private float hintCooldown = 60f;
    

    private List<PlayerData> players;
    private int[] skipTurns;
    private int[] pairsCollected;
    private int current;
    private bool humanTurnActive;
    private bool gameOver;
    private float elapsed;
    private Button hintButton;
    private TMP_Text hintTimerText;
    private string hintReadyLabel = "";
    private float hintRemaining;   // секунды до следующей подсказки

    private Transform hud;
    private TMP_Text[] rows;
    private TMP_Text messageText;

    private static readonly Color Gold = new Color(1f, 0.85f, 0.25f);
    private static readonly Color Dark = new Color(0.25f, 0.15f, 0.05f);

    // ---------------------------------------------------------- Запуск
    private void Awake()
    {
        if (!GameSession.LoadPlayers())
            GameSession.CreatePlayers("Player", 0, 3, 6);   // запуск сцены напрямую, для теста

        players = GameSession.players;
        foreach (var p in players) { p.tileIndex = 0; p.score = 0; p.goodHits = 0; p.badHits = 0; }
        skipTurns = new int[players.Count];
        pairsCollected = new int[players.Count];

        BuildHUD();   // здесь же создаётся кнопка "Pause", которую найдёт PauseMenu
        if (track != null) track.Setup(players);
    }

    private void Start()
    {
        if (pauseMenu == null) pauseMenu = FindFirstObjectByType<PauseMenu>();
        board.PairMatched += OnPairMatched;
        SetupHintButton();
        current = 0;
        StartTurn();
    }

        private void Update()
    {
        if (!gameOver) elapsed += Time.deltaTime;

        // на паузе Time.timeScale = 0, поэтому таймер подсказки тоже стоит
        if (hintRemaining > 0f) hintRemaining -= Time.deltaTime;
        UpdateHintButton();

        bool paused = pauseMenu != null && pauseMenu.IsPaused;
        board.InputEnabled = humanTurnActive && !paused && !gameOver;
    }

    // ---------------------------------------------------------- Ходы
    private void StartTurn()
    {
        if (gameOver) return;
        RefreshHUD();
        if (track != null) track.SetActivePlayer(current);

        PlayerData p = players[current];

        if (skipTurns[current] > 0)
        {
            skipTurns[current]--;
            ShowMessage(p.name + " skips a turn!");
            StartCoroutine(NextTurnAfter(false));
            return;
        }

        if (p.isHuman)
        {
            ShowMessage("Your turn! Find a free pair");
            humanTurnActive = true;
        }
        else
        {
            ShowMessage(p.name + " is thinking...");
            StartCoroutine(BotTurn());
        }
    }

    private IEnumerator BotTurn()
    {
        yield return new WaitForSeconds(botThinkTime);
        if (gameOver) yield break;

        if (!board.TryFindPair(out MahjongTile a, out MahjongTile b)) yield break;

        board.SelectOrMatch(a);
        yield return new WaitForSeconds(0.4f);
        if (gameOver) yield break;
        board.SelectOrMatch(b);
    }

        private void OnPairMatched(MahjongTile a, MahjongTile b)
    {
        humanTurnActive = false;
        PlayerData p = players[current];
        bool extraTurn = false;
        pairsCollected[current]++;

        switch (a.Kind)
        {
            case TileKind.Bonus:
                p.score += bonusPoints;
                p.goodHits++;
                extraTurn = true;
                ShowMessage(p.name + ": BONUS! +" + bonusPoints + " points and one more turn");
                Sfx(s => s.Bonus());
                break;

            case TileKind.Penalty:
                p.score = Mathf.Max(0, p.score - penaltyPoints);
                p.badHits++;
                skipTurns[current]++;
                ShowMessage(p.name + ": ICE! -" + penaltyPoints + " points and skips next turn");
                Sfx(s => s.Penalty());
                break;

            default:
                p.score += pairPoints;
                ShowMessage(p.name + " matched a pair (+" + pairPoints + ")");
                Sfx(s => s.Match());
                break;
        }

        RefreshHUD();
        if (track != null) track.OnScoreChanged(current, p.score, a.Kind);

        if (board.TilesLeft == 0) { EndGame("All tiles collected!"); return; }

        StartCoroutine(NextTurnAfter(extraTurn));
    }

    private IEnumerator NextTurnAfter(bool extraTurn)
    {
        yield return new WaitForSeconds(turnDelay);
        while (board.IsBusy) yield return null;
        if (gameOver) yield break;

        // среди свободных костей пар нет: игра окончена, кости на столе не трогаем
        if (!board.TryFindPair(out _, out _))
        {
            EndGame("No more pairs left!");
            yield break;
        }

        if (!extraTurn) current = (current + 1) % players.Count;
        StartTurn();
    }

    // Больше очков = лидер; при равенстве больше собранных пар
    private PlayerData Leader()
    {
        int best = 0;
        for (int i = 1; i < players.Count; i++)
        {
            if (players[i].score > players[best].score ||
                (players[i].score == players[best].score && pairsCollected[i] > pairsCollected[best]))
                best = i;
        }
        return players[best];
    }

    // ---------------------------------------------------------- Конец игры
        private void EndGame(string reason)
    {
        gameOver = true;
        humanTurnActive = false;

        PlayerData winner = Leader();
        if (track != null)
        {
            track.SetActivePlayer(-1);
            track.Celebrate(players.IndexOf(winner));
        }
        GameSession.winnerName = winner.name;
        GameSession.playTime = elapsed;

        Sfx(s => s.Win());
        RefreshHUD();
        ShowMessage(reason);
        ShowResult(winner, reason);
        LeaderboardData.SaveGame(players, winner, elapsed, LeaderboardData.Mahjong);
    }

    private void PlayAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneChangerScript changer = FindFirstObjectByType<SceneChangerScript>();
        if (changer != null && changer.fadeScript != null) changer.GoToMenu();
        else SceneManager.LoadScene("MainMenu");
    }

    // ---------------------------------------------------------- HUD
    private void BuildHUD()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        var canvasGO = new GameObject("MahjongHUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        hud = canvasGO.transform;

        // панель игроков (слева сверху)
        RectTransform panel = NewRect("PlayersPanel", hud);
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0f, 1f);
        panel.anchoredPosition = new Vector2(30f, -30f);
        panel.sizeDelta = new Vector2(560f, 100f);
        panel.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.45f);
        var v = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        v.padding = new RectOffset(20, 20, 15, 15);
        v.spacing = 6;
        v.childControlWidth = v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;
        panel.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        rows = new TMP_Text[players.Count];
        for (int i = 0; i < players.Count; i++)
        {
            rows[i] = LeaderboardUI.MakeText(panel, "", 34, TextAlignmentOptions.MidlineLeft, Color.white, font);
            rows[i].gameObject.AddComponent<LayoutElement>().preferredHeight = 48;
        }

                // сообщения (сверху по центру)
        RectTransform msg = NewRect("Message", hud);
        msg.anchorMin = msg.anchorMax = msg.pivot = new Vector2(0.5f, 1f);
        msg.anchoredPosition = new Vector2(0f, -30f);
        msg.sizeDelta = new Vector2(800f, 120f);
        messageText = LeaderboardUI.MakeText(msg, "", 40, TextAlignmentOptions.Center, Color.white, font);
        messageText.fontStyle = FontStyles.Bold;
        messageText.outlineWidth = 0.25f;                  // чёрная обводка, чтобы читалось на красном фоне
        messageText.outlineColor = new Color32(0, 0, 0, 255);
        Stretch(messageText.rectTransform);

        // кнопка паузы: если в сцене уже есть твоя кнопка "Pause", своей не создаём
        if (GameObject.Find("Pause") == null)
        {
            Button pause = MakeButton(hud, "Pause", "PAUSE", 40);
            RectTransform pr = (RectTransform)pause.transform;
            pr.anchorMin = pr.anchorMax = pr.pivot = new Vector2(1f, 1f);
            pr.anchoredPosition = new Vector2(-30f, -30f);
            pr.sizeDelta = new Vector2(220f, 80f);
        }
    }

    private void RefreshHUD()
    {
        for (int i = 0; i < players.Count; i++)
        {
            PlayerData p = players[i];
            bool isCurrent = (i == current) && !gameOver;
            string marker = isCurrent ? "> " : "   ";
            string you = p.isHuman ? " (you)" : "";
            string skip = skipTurns[i] > 0 ? "  [skip]" : "";
            rows[i].text = marker + p.name + you + "   " + p.score + " P" + skip;
            rows[i].color = isCurrent ? Gold : Color.white;
        }
    }

    private void ShowMessage(string text)
    {
        if (messageText != null) messageText.text = text;
    }

    private void ShowResult(PlayerData winner, string reason)
    {
        RectTransform dim = NewRect("ResultDim", hud);
        Stretch(dim);
        dim.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);

        RectTransform card = NewRect("ResultCard", dim);
        card.anchorMin = card.anchorMax = card.pivot = new Vector2(0.5f, 0.5f);
        card.sizeDelta = new Vector2(820f, 100f);
        card.gameObject.AddComponent<Image>().color = new Color(0.93f, 0.88f, 0.70f, 0.97f);
        var v = card.gameObject.AddComponent<VerticalLayoutGroup>();
        v.padding = new RectOffset(40, 40, 30, 40);
        v.spacing = 14;
        v.childAlignment = TextAnchor.UpperCenter;
        v.childControlWidth = v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;
        card.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        AddLabel(card, "WINNER: " + winner.name, 60, 90, true);
        AddLabel(card, reason + "   Time " + LeaderboardData.FormatTime(elapsed), 34, 50, false);

        var sorted = new List<PlayerData>(players);
        sorted.Sort((x, y) => y.score.CompareTo(x.score));
        for (int i = 0; i < sorted.Count; i++)
        {
            PlayerData p = sorted[i];
            AddLabel(card, (i + 1) + ".  " + p.name + "   " + p.score + " P", 36, 56, false);
        }

        Button again = MakeButton(card, "Btn_PlayAgain", "PLAY AGAIN", 44);
        again.gameObject.AddComponent<LayoutElement>().preferredHeight = 90;
        again.onClick.AddListener(PlayAgain);

        Button menu = MakeButton(card, "Btn_Menu", "MAIN MENU", 44);
        menu.gameObject.AddComponent<LayoutElement>().preferredHeight = 90;
        menu.onClick.AddListener(GoToMenu);
    }

    // ---------------------------------------------------------- Помощники UI
    private void AddLabel(Transform parent, string text, float size, float height, bool bold)
    {
        TMP_Text t = LeaderboardUI.MakeText(parent, text, size, TextAlignmentOptions.Center, Dark, font);
        if (bold) t.fontStyle = FontStyles.Bold;
        t.gameObject.AddComponent<LayoutElement>().preferredHeight = height;
    }

    private Button MakeButton(Transform parent, string objName, string text, float fontSize)
    {
        RectTransform rt = NewRect(objName, parent);
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(0.36f, 0.70f, 0.20f);

        Button b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        ColorBlock cb = b.colors;
        cb.highlightedColor = new Color(0.8f, 1f, 0.7f);
        cb.pressedColor = new Color(0.6f, 0.8f, 0.5f);
        b.colors = cb;
        b.onClick.AddListener(() => Sfx(s => s.Click()));

        TMP_Text t = LeaderboardUI.MakeText(rt, text, fontSize, TextAlignmentOptions.Center, Color.white, font);
        t.fontStyle = FontStyles.Bold;
        Stretch(t.rectTransform);
        return b;
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static void Sfx(UnityAction<SoundEffectsScript> play)
    {
        if (SoundEffectsScript.Instance != null) play(SoundEffectsScript.Instance);
    }

        // ---------------------------------------------------------- Подсказка
    private void SetupHintButton()
    {
        GameObject obj = GameObject.Find("Hint");
        if (obj != null) hintButton = obj.GetComponent<Button>();

        // запасной вариант, если своей кнопки "Hint" в сцене нет
        if (hintButton == null)
        {
            hintButton = MakeButton(hud, "Hint", "HINT", 40);
            RectTransform r = (RectTransform)hintButton.transform;
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(1f, 1f);
            r.anchoredPosition = new Vector2(-30f, -130f);
            r.sizeDelta = new Vector2(220f, 80f);
        }

        hintTimerText = hintButton.GetComponentInChildren<TMP_Text>(true);
        if (hintTimerText == null)
        {
            hintTimerText = LeaderboardUI.MakeText(hintButton.transform, "", 48,
                TextAlignmentOptions.Center, Color.white, font);
            hintTimerText.fontStyle = FontStyles.Bold;
            Stretch(hintTimerText.rectTransform);
        }
        hintReadyLabel = hintTimerText.text;   // что показывать, когда подсказка готова

        hintButton.onClick.AddListener(UseHint);
    }

    private bool CanUseHint()
    {
        bool paused = pauseMenu != null && pauseMenu.IsPaused;
        return humanTurnActive && !gameOver && !paused && hintRemaining <= 0f && !board.IsBusy;
    }

    private void UseHint()
    {
        if (!CanUseHint()) return;

        if (!board.ShowHint())
        {
            ShowMessage("No pairs to show");
            return;
        }

        hintRemaining = hintCooldown;
        Sfx(s => s.Click());
        ShowMessage("Hint: look at the glowing tiles!");
    }

    private void UpdateHintButton()
    {
        if (hintButton == null) return;

        hintButton.interactable = CanUseHint();

        if (hintTimerText != null)
            hintTimerText.text = hintRemaining > 0f
                ? LeaderboardData.FormatTime(hintRemaining)   // например 00:42
                : hintReadyLabel;
    }
}