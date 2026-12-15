using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Повесить на ScriptHolder в сцене Circus.
// Панель паузы строится кодом. Открывается кнопкой "Pause" в сцене или клавишей Esc / P.
public class PauseMenu : MonoBehaviour
{
    public TMP_FontAsset font;                 // необязательно
    public Sprite buttonSprite;                // необязательно (спрайт зелёной кнопки)
    public Color buttonColor = new Color(0.36f, 0.70f, 0.20f);

    GameObject root, mainCard, leaderCard, settingsCard;
    RectTransform leaderRows;
    bool paused;

    public bool IsPaused => paused;

    void Start()
    {
        BuildUI();
        root.SetActive(false);

        GameObject pauseObj = GameObject.Find("Pause");
        Button b = pauseObj != null ? pauseObj.GetComponent<Button>() : null;
        if (b != null) b.onClick.AddListener(Toggle);
        else Debug.LogWarning("PauseMenu: объект 'Pause' с Button не найден, работает только Esc / P");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)) Toggle();
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    public void Toggle()
    {
        if (paused) Resume(); else Pause();
    }

    public void Pause()
    {
        paused = true;
        Time.timeScale = 0f;
        root.SetActive(true);
        ShowCard(mainCard);
    }

    public void Resume()
    {
        paused = false;
        Time.timeScale = 1f;
        root.SetActive(false);
    }

        void ShowLeaderboard()
    {
        string game = SceneManager.GetActiveScene().name == "Mahjong"
            ? LeaderboardData.Mahjong
            : LeaderboardData.Circus;

        LeaderboardUI.BuildRows(leaderRows, LeaderboardData.Load(game), 5, font);
        ShowCard(leaderCard);
    }

    void GoToMainMenu()
    {
        Time.timeScale = 1f;
        paused = false;
        SceneChangerScript changer = FindFirstObjectByType<SceneChangerScript>();
        if (changer != null) changer.GoToMenu();
        else SceneManager.LoadScene("MainMenu");
    }

    void ShowCard(GameObject card)
    {
        mainCard.SetActive(card == mainCard);
        leaderCard.SetActive(card == leaderCard);
        settingsCard.SetActive(card == settingsCard);
    }

    // ------------------------------------------------------------ UI

    void BuildUI()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        root = new GameObject("PauseUI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // затемнение
        RectTransform dim = NewRect("Dim", root.transform);
        Stretch(dim);
        Image dimImg = dim.gameObject.AddComponent<Image>();
        dimImg.color = new Color(0f, 0f, 0f, 0.6f);

        // --- главная панель
        mainCard = MakeCard("MainCard", dim, 640);
        AddTitle(mainCard.transform, "PAUSED");
        AddButton(mainCard.transform, "CONTINUE", Resume);
        AddButton(mainCard.transform, "LEADERBOARD", ShowLeaderboard);
        AddButton(mainCard.transform, "SETTINGS", () => ShowCard(settingsCard));
        AddButton(mainCard.transform, "MAIN MENU", GoToMainMenu);

        // --- лидерборд
        leaderCard = MakeCard("LeaderCard", dim, 820);
        AddTitle(leaderCard.transform, "LEADERBOARD");
        leaderRows = NewRect("Rows", leaderCard.transform);
        VerticalLayoutGroup rv = leaderRows.gameObject.AddComponent<VerticalLayoutGroup>();
        rv.spacing = 8;
        rv.childControlWidth = true;
        rv.childControlHeight = true;
        rv.childForceExpandWidth = true;
        rv.childForceExpandHeight = false;
        leaderRows.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        AddButton(leaderCard.transform, "BACK", () => ShowCard(mainCard));

        // --- настройки (громкость)
        settingsCard = MakeCard("SettingsCard", dim, 820);
        AddTitle(settingsCard.transform, "SETTINGS");
        float music = MusicPlaylist.Instance != null ? MusicPlaylist.Instance.Volume : 0.8f;
        float sfx = SoundEffectsScript.Instance != null ? SoundEffectsScript.Instance.Volume : 0.8f;
        AddSlider(settingsCard.transform, "MUSIC", music, v =>
        {
            if (MusicPlaylist.Instance != null) MusicPlaylist.Instance.SetVolume(v);
        });
        AddSlider(settingsCard.transform, "EFFECTS", sfx, v =>
        {
            if (SoundEffectsScript.Instance != null) SoundEffectsScript.Instance.SetVolume(v);
        });
        AddButton(settingsCard.transform, "BACK", () => ShowCard(mainCard));
    }

    static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    GameObject MakeCard(string name, Transform parent, float width)
    {
        RectTransform rt = NewRect(name, parent);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(width, 100);

        Image bg = rt.gameObject.AddComponent<Image>();
        bg.color = new Color(0.93f, 0.88f, 0.70f, 0.97f);

        VerticalLayoutGroup v = rt.gameObject.AddComponent<VerticalLayoutGroup>();
        v.padding = new RectOffset(40, 40, 30, 40);
        v.spacing = 18;
        v.childAlignment = TextAnchor.UpperCenter;
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;

        ContentSizeFitter f = rt.gameObject.AddComponent<ContentSizeFitter>();
        f.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        return rt.gameObject;
    }

    void AddTitle(Transform parent, string text)
    {
        TMP_Text t = LeaderboardUI.MakeText(parent, text, 64,
            TextAlignmentOptions.Center, new Color(0.25f, 0.15f, 0.05f), font);
        t.fontStyle = FontStyles.Bold;
        t.gameObject.AddComponent<LayoutElement>().preferredHeight = 100;
    }

    void AddButton(Transform parent, string text, UnityAction onClick)
    {
        RectTransform rt = NewRect("Btn_" + text, parent);
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = buttonColor;
        if (buttonSprite != null) { img.sprite = buttonSprite; img.type = Image.Type.Sliced; }

        Button b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        ColorBlock cb = b.colors;
        cb.highlightedColor = new Color(0.8f, 1f, 0.7f);
        cb.pressedColor = new Color(0.6f, 0.8f, 0.5f);
        b.colors = cb;
        b.onClick.AddListener(() =>
        {
            if (SoundEffectsScript.Instance != null) SoundEffectsScript.Instance.Click();
        });
        b.onClick.AddListener(onClick);

        rt.gameObject.AddComponent<LayoutElement>().preferredHeight = 90;

        TMP_Text t = LeaderboardUI.MakeText(rt, text, 44, TextAlignmentOptions.Center, Color.white, font);
        t.fontStyle = FontStyles.Bold;
        Stretch(t.rectTransform);
    }

    void AddSlider(Transform parent, string label, float value, UnityAction<float> onChange)
    {
        RectTransform row = NewRect("Row_" + label, parent);
        row.gameObject.AddComponent<LayoutElement>().preferredHeight = 80;

        TMP_Text t = LeaderboardUI.MakeText(row, label, 40, TextAlignmentOptions.MidlineLeft,
            new Color(0.25f, 0.15f, 0.05f), font);
        t.rectTransform.anchorMin = new Vector2(0f, 0f);
        t.rectTransform.anchorMax = new Vector2(0.3f, 1f);
        t.rectTransform.offsetMin = t.rectTransform.offsetMax = Vector2.zero;

        RectTransform sr = NewRect("Slider", row);
        sr.anchorMin = new Vector2(0.32f, 0f);
        sr.anchorMax = new Vector2(1f, 1f);
        sr.offsetMin = sr.offsetMax = Vector2.zero;

        RectTransform bg = NewRect("Background", sr);
        bg.anchorMin = new Vector2(0f, 0.35f);
        bg.anchorMax = new Vector2(1f, 0.65f);
        bg.offsetMin = bg.offsetMax = Vector2.zero;
        bg.gameObject.AddComponent<Image>().color = new Color(0.15f, 0.12f, 0.08f, 0.9f);

        RectTransform fillArea = NewRect("Fill Area", sr);
        fillArea.anchorMin = new Vector2(0f, 0.35f);
        fillArea.anchorMax = new Vector2(1f, 0.65f);
        fillArea.offsetMin = new Vector2(5, 0);
        fillArea.offsetMax = new Vector2(-15, 0);

        RectTransform fill = NewRect("Fill", fillArea);
        fill.sizeDelta = new Vector2(10, 0);
        fill.gameObject.AddComponent<Image>().color = buttonColor;

        RectTransform handleArea = NewRect("Handle Slide Area", sr);
        Stretch(handleArea);
        handleArea.offsetMin = new Vector2(10, 0);
        handleArea.offsetMax = new Vector2(-10, 0);

        RectTransform handle = NewRect("Handle", handleArea);
        handle.sizeDelta = new Vector2(34, 50);
        Image hImg = handle.gameObject.AddComponent<Image>();
        hImg.color = Color.white;

        Slider s = sr.gameObject.AddComponent<Slider>();
        s.fillRect = fill;
        s.handleRect = handle;
        s.targetGraphic = hImg;
        s.direction = Slider.Direction.LeftToRight;
        s.minValue = 0f;
        s.maxValue = 1f;
        s.SetValueWithoutNotify(value);
        s.onValueChanged.AddListener(onChange);
    }
}
