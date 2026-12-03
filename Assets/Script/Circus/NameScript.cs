using TMPro;
using UnityEngine;

public class NameScript : MonoBehaviour
{
    TextMeshPro tMP;

    void Awake()
    {
        // раньше Find("NameField") падал с ошибкой, если объект лежал не на первом уровне -> игрок не создавался
        Transform t = transform.Find("NameField");
        if (t != null) tMP = t.GetComponent<TextMeshPro>();
        if (tMP == null) tMP = GetComponentInChildren<TextMeshPro>(true);
        if (tMP == null) Debug.LogWarning("NameScript: NameField (TextMeshPro) не найден на " + name);
    }

    public void SetPlayerName(string playerName)
    {
        if (tMP == null) return;
        tMP.text = playerName;
        tMP.color = new Color32(
            (byte)Random.Range(0, 255),
            (byte)Random.Range(0, 255),
            (byte)Random.Range(0, 255),
            255);
    }
}
