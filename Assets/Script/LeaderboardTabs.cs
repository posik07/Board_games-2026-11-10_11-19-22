using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardTabs : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private RectTransform rowsContainer;   // сюда строятся строки таблицы
    [SerializeField] private Button circusTab;
    [SerializeField] private Button mahjongTab;
    [SerializeField] private Button resetButton;
    [SerializeField] private TMP_Text titleText;            // необязательно
    [SerializeField] private TMP_Text resetLabel;           // текст на кнопке Reset, необязательно
    [SerializeField] private TMP_FontAsset font;            // необязательно

    [Header("Settings")]
    [SerializeField] private int maxRows = 10;
    [SerializeField] private Color activeColor = new Color(1f, 0.85f, 0.25f);
    [SerializeField] private Color inactiveColor = new Color(0.6f, 0.6f, 0.6f);

    private string current = LeaderboardData.Circus;
    private bool confirming;
    private float confirmTimer;
    private string resetDefaultText = "RESET";

    private void Start()
    {
        circusTab.onClick.AddListener(() => Show(LeaderboardData.Circus));
        mahjongTab.onClick.AddListener(() => Show(LeaderboardData.Mahjong));
        resetButton.onClick.AddListener(OnResetClicked);

        if (resetLabel != null && !string.IsNullOrEmpty(resetLabel.text))
            resetDefaultText = resetLabel.text;

        Show(LeaderboardData.Circus);
    }

    private void Update()
    {
        if (!confirming) return;
        confirmTimer -= Time.unscaledDeltaTime;
        if (confirmTimer <= 0f) CancelConfirm();
    }

    private void Show(string game)
    {
        current = game;
        CancelConfirm();

        LeaderboardUI.BuildRows(rowsContainer, LeaderboardData.Load(game), maxRows, font);

        if (titleText != null)
            titleText.text = game == LeaderboardData.Circus ? "CIRCUS" : "MAHJONG";

        if (circusTab.image != null)
            circusTab.image.color = game == LeaderboardData.Circus ? activeColor : inactiveColor;
        if (mahjongTab.image != null)
            mahjongTab.image.color = game == LeaderboardData.Mahjong ? activeColor : inactiveColor;
    }

    private void OnResetClicked()
    {
        if (!confirming)
        {
            confirming = true;
            confirmTimer = 3f;
            SetResetLabel("SURE?");
            return;
        }

        LeaderboardData.Clear(current);
        Show(current);
    }

    private void CancelConfirm()
    {
        confirming = false;
        SetResetLabel(resetDefaultText);
    }

    private void SetResetLabel(string text)
    {
        if (resetLabel != null) resetLabel.text = text;
    }
}