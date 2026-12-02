using UnityEngine;

public class DebugOverlay : MonoBehaviour
{
    PlayerScript ps;
    BoardPath bp;
    DiceRollScript dice;
    Rigidbody rb;

    void Start()
    {
        ps = FindFirstObjectByType<PlayerScript>();
        bp = FindFirstObjectByType<BoardPath>();
        dice = FindFirstObjectByType<DiceRollScript>();
        if (dice != null) rb = dice.GetComponent<Rigidbody>();
    }

    void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.label) { fontSize = 18 };
        style.normal.textColor = Color.yellow;

        string s = "Scene: " + gameObject.scene.name + "\n";
        s += "GameSession.players: " + GameSession.players.Count + "\n";
        s += "PlayerScript: " + (ps != null ? "found, spawned=" + ps.spawnedPlayers.Count : "NOT FOUND") + "\n";
        s += "BoardPath: " + (bp != null ? "found, tiles=" + bp.TileCount : "NOT FOUND") + "\n";

        if (ps != null && ps.spawnedPlayers.Count > 0 && ps.spawnedPlayers[0] != null)
        {
            var p = ps.spawnedPlayers[0];
            var sr = p.GetComponentInChildren<SpriteRenderer>();
            s += "Player0 pos: " + p.transform.position +
                 (sr != null ? ", visible=" + sr.isVisible : ", no SpriteRenderer") + "\n";
        }

        if (dice != null && rb != null)
            s += "Dice: kinematic=" + rb.isKinematic + ", speed=" + rb.linearVelocity.magnitude.ToString("F2") +
                 ", isLanded=" + dice.isLanded + ", face='" + dice.diceFaceNumb + "'\n";
        else
            s += "Dice: NOT FOUND\n";

        s += "timeScale: " + Time.timeScale;
        GUI.Label(new Rect(10, 10, 900, 300), s, style);
    }
}