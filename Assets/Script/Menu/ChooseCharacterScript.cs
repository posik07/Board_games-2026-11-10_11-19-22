using System.Collections.Generic;
using UnityEngine;
using TMPro;
using static UnityEditor.Experimental.GraphView.GraphView;

public class ChooseCharacterScript : MonoBehaviour
{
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
    bool AllPicked => picked.Count >= playerCount;

    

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
        picked.Clear();          // выбор игроков начинается заново
        ShowStep();
    }

    string StepText()
    {
        return "Player " + (picked.Count + 1) + " / " + playerCount;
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
            SetLabel(StepText() + " - name: at least 3 letters!");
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
            SetLabel("Let's play!");
        }
    }


    public void Play()
    {
        if (!AllPicked)
        {
            SetLabel(StepText() + " - press the checkmark!");
            return;
        }

        // Передаём выбранных игроков в GameSession
        GameSession.SetPlayers(picked);

        // Сохраняем весь список перед загрузкой сцены
        GameSession.SavePlayers();

        Debug.Log("Starting Circus with " + GameSession.players.Count + " players");

        StartCoroutine(sceneChangerScript.Delay(
            "play",
            picked[0].characterIndex,
            picked[0].name,
            playerCount
        ));
    }

}