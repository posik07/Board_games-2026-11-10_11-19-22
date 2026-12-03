using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Повесить на ScriptHolder в сцене Leaderboard.
// Если container не назначен - панель с результатами создаётся сама.
public class LeaderboardScene : MonoBehaviour
{
    public RectTransform container;     // необязательно: свой контейнер из сцены
    public TMP_FontAsset font;          // необязательно: шрифт игры
    public int maxRows = 8;

    void Start()
    {
        if (container == null) container = CreatePanel();
        LeaderboardUI.BuildRows(container, LeaderboardData.Load(), maxRows, font);
    }

    RectTransform CreatePanel()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("LeaderboardScene: Canvas not found!");
            return null;
        }

        GameObject panel = new GameObject("ResultsPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas.transform, false);
        panel.GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.15f, 0.85f);
        panel.GetComponent<Image>().raycastTarget = false;

        // под затемнением (Overlay), чтобы не светиться во время fade
        Transform ov = canvas.transform.Find("Overlay");
        if (ov != null) panel.transform.SetSiblingIndex(ov.GetSiblingIndex());

        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(820, 620);
        rt.anchoredPosition = new Vector2(0, -40);

        VerticalLayoutGroup v = panel.AddComponent<VerticalLayoutGroup>();
        v.padding = new RectOffset(30, 30, 20, 20);
        v.spacing = 8;
        v.childAlignment = TextAnchor.UpperCenter;
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;

        TMP_Text title = LeaderboardUI.MakeText(panel.transform, "LEADERBOARD", 52,
            TextAlignmentOptions.Center, Color.white, font);
        title.gameObject.AddComponent<LayoutElement>().preferredHeight = 90;

        return rt;
    }
}
