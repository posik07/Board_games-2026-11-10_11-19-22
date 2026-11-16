using UnityEngine;
using TMPro;

public class ChooseCharacterScript : MonoBehaviour
{
    public GameObject[] characters;
    int characterIndex;

    public GameObject inputField;
    string characterName;

    public TMP_Dropdown playerCountDropdown;   // novoe pole
    public int playerCount = 1;                // po umolchaniyu 1 igrok

    public SceneChangerScript sceneChangerScript;

    void Awake()
    {
        characterIndex = 0;
        foreach (GameObject character in characters)
        {
            character.SetActive(false);
        }
        characters[characterIndex].SetActive(true);

        // nastroyka dropdown
        playerCountDropdown.ClearOptions();
        playerCountDropdown.AddOptions(new System.Collections.Generic.List<string>
        {
            "1 Player",
            "1 & 2 Player"
        });
        playerCountDropdown.value = 0;
        playerCountDropdown.RefreshShownValue();
        playerCountDropdown.onValueChanged.AddListener(OnPlayerCountChanged);
    }

    public void OnPlayerCountChanged(int index)
    {
        // index 0 = "1 Player", index 1 = "1 & 2 Player"
        playerCount = index + 1;
    }

    public void PreviousCharacter()
    {
        characters[characterIndex].SetActive(false);
        characterIndex--;
        if (characterIndex == -1)
            characterIndex = characters.Length - 1;

        characters[characterIndex].SetActive(true);
    }

    public void NextCharacter()
    {
        characters[characterIndex].SetActive(false);
        characterIndex++;
        if (characterIndex == characters.Length)
            characterIndex = 0;

        characters[characterIndex].SetActive(true);
    }

    public void Play()
    {
        characterName = inputField.GetComponent<TMP_InputField>().text;
        if (characterName.Length > 2)
        {
            PlayerPrefs.SetInt("SelectedCharacter", characterIndex);
            PlayerPrefs.SetString("PlayerName", characterName);
            PlayerPrefs.SetInt("PlayerCount", playerCount);   // 1 ili 2
            /* StartCoroutine(
                sceneChangerScript.Delay("play", characterIndex, characterName, playerCount));*/
        }
        else
            inputField.GetComponent<TMP_InputField>().Select();
    }
}