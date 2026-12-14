using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ChooseCharacterScript : MonoBehaviour
{
    public GameSelectMenu gameSelectMenu;

    public GameObject[] characters;
    int characterIndex;

    public GameObject inputField;

    public TMP_Dropdown playerCountDropdown;
    public int playerCount = GameSession.MinPlayers;

    [Header("UI")]
    public TMP_Text playerLabel;        // "Player 1 / 3" -> "Let's play!"
    public GameObject confirmButton;    // кнопка-галочка

    public SceneChangerScript sceneChangerScript;

    readonly List<PlayerData> picked = new List<PlayerData>();
    bool AllPicked => picked.Count >= 1;   // выбираем только себя, остальные - боты

    

    void Awake()
    {
        characterIndex = 0;
        foreach (GameObject character in characters)
            character.SetActive(false);
        characters[characterIndex].SetActive(true);

        playerCountDropdown.ClearOptions();
        var options = new List<string>();
        for (int i = GameSession.MinPlayers; i <= GameSession.MaxPlayers; i++)
            options.Add(i + " Players");
        playerCountDropdown.AddOptions(options);
        playerCountDropdown.value = 0;
        playerCount = GameSession.MinPlayers;
        playerCountDropdown.RefreshShownValue();
        playerCountDropdown.onValueChanged.AddListener(OnPlayerCountChanged);

        ShowStep();
    }

    public void OnPlayerCountChanged(int index)
    {
        playerCount = index + GameSession.MinPlayers;
        if (AllPicked) SetLabel(ReadyText());
        else ShowStep();
    }

    public void StartMahjong()
{
    Debug.Log("Starting Mahjong with " + GameSession.players.Count + " players");
    sceneChangerScript.StartMahjong();
}

    string StepText()
    {
        return "Your name & hero  (+" + (playerCount - 1) + " bots)";
    }

    string ReadyText()
    {
        return "Let's play!  (+" + (playerCount - 1) + " bots)";
    }

    void SetLabel(string text)
    {
        if (playerLabel != null) playerLabel.text = text;
    }

    bool IsTaken(int index)
    {
        foreach (var p in picked)
            if (p.characterIndex == index) return true;
        return false;
    }

    void ShowCharacter(int index)
    {
        characters[characterIndex].SetActive(false);
        characterIndex = index;
        characters[characterIndex].SetActive(true);
    }

    // Подготовка экрана для следующего игрока
    void ShowStep()
    {
        SetLabel(StepText());

        var input = inputField.GetComponent<TMP_InputField>();
        input.text = "";
        input.interactable = true;
        if (confirmButton != null) confirmButton.SetActive(true);

        int free = 0;
        while (free < characters.Length - 1 && IsTaken(free)) free++;
        ShowCharacter(free);
    }

    public void PreviousCharacter()
    {
        int i = characterIndex;
        for (int n = 0; n < characters.Length; n++)
        {
            i--;
            if (i < 0) i = characters.Length - 1;
            if (!IsTaken(i)) break;
        }
        ShowCharacter(i);
    }

    public void NextCharacter()
    {
        int i = characterIndex;
        for (int n = 0; n < characters.Length; n++)
        {
            i++;
            if (i >= characters.Length) i = 0;
            if (!IsTaken(i)) break;
        }
        ShowCharacter(i);
    }

    // Кнопка-галочка: подтверждает текущего игрока
    public void ConfirmPlayer()
    {
        if (AllPicked) return;

        var input = inputField.GetComponent<TMP_InputField>();
        string playerName = input.text.Trim();

        if (playerName.Length <= 2)
        {
            SetLabel("Name: at least 3 letters!");
            input.Select();
            return;
        }

        picked.Add(new PlayerData
        {
            name = playerName,
            characterIndex = characterIndex,
            isHuman = true
        });

        if (!AllPicked)
        {
            ShowStep();
            input.Select();
        }
        else
        {
            input.text = "";
            input.interactable = false;
            if (confirmButton != null) confirmButton.SetActive(false);
            SetLabel(ReadyText());
        }
    }


  // Кнопка подтверждения: готовим игроков и открываем меню выбора игры
public void Play()
{
    if (!AllPicked)
    {
        SetLabel(StepText() + " - press the checkmark!");
        return;
    }

    var all = GameSession.BuildWithBots(picked[0], playerCount, characters.Length);
    GameSession.SetPlayers(all);
    GameSession.SavePlayers();

    gameSelectMenu.OpenGameSelect();
}

// Кнопка "Cirks" в новом меню
public void StartCircus()
{
    Debug.Log("Starting Circus with " + GameSession.players.Count + " players");
    StartCoroutine(sceneChangerScript.Delay(
        "play", picked[0].characterIndex, picked[0].name, playerCount));
}

}