using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TMP_Text infoText;
    public float stepTime = 0.35f;
    public float hopHeight = 0.25f;
    public float rollTimeout = 10f;

    PlayerScript playerScript;
    BoardPath board;
    DiceRollScript dice;
    Rigidbody diceRb;
    float startTime;

    void Start()
    {
        playerScript = FindFirstObjectByType<PlayerScript>();
        board = FindFirstObjectByType<BoardPath>();
        dice = FindFirstObjectByType<DiceRollScript>();

        if (playerScript == null || board == null || dice == null)
        {
            Debug.LogError("GameManager: нужны PlayerScript, BoardPath и DiceRollScript в сцене!");
            return;
        }
        diceRb = dice.GetComponent<Rigidbody>();
        StartCoroutine(GameLoop());
    }

    IEnumerator GameLoop()
    {
        yield return null;   // ждём, пока PlayerScript создаст игроков

        int count = GameSession.players.Count;
        if (count == 0 || playerScript.spawnedPlayers.Count != count)
        {
            Debug.LogError("GameManager: игроки не созданы (проверь Player Prefabs в PlayerScript).");
            yield break;
        }

        startTime = Time.time;
        int current = 0;

        while (true)
        {
            PlayerData data = GameSession.players[current];
            Transform tr = playerScript.spawnedPlayers[current].transform;
            Animator anim = tr.GetComponentInChildren<Animator>();

            Show(data.name + ": throw the dice!");
            int roll = 0;
            yield return WaitForRoll(r => roll = r);
            Show(data.name + " rolled " + roll);
            yield return new WaitForSeconds(0.4f);

            int last = board.TileCount - 1;
            int target = Mathf.Min(data.tileIndex + roll, last);
            yield return MoveTo(current, tr, anim, data.tileIndex, target);
            data.tileIndex = target;

            TileType type = board.GetTileType(data.tileIndex);
            if (type == TileType.Good)
            {
                data.goodHits++;
                Show(data.name + ": good tile! +" + board.goodBonus);
                yield return new WaitForSeconds(0.6f);
                int t2 = Mathf.Min(data.tileIndex + board.goodBonus, last);
                yield return MoveTo(current, tr, anim, data.tileIndex, t2);
                data.tileIndex = t2;
            }
            else if (type == TileType.Bad)
            {
                data.badHits++;
                Show(data.name + ": bad tile! -" + board.badPenalty);
                CharacterAnimation.Hurt(anim);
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

    // Ждём бросок (кубик начинает двигаться), потом остановку и число.
    IEnumerator WaitForRoll(System.Action<int> result)
    {
        while (true)
        {
            // 1) кубик бросили
            while (diceRb.isKinematic || diceRb.linearVelocity.sqrMagnitude < 0.5f)
                yield return null;

            // 2) кубик остановился, и число определилось
            float timer = 0f, stable = 0f;
            bool ok = false;
            while (timer < rollTimeout)
            {
                bool still = !diceRb.isKinematic &&
                             diceRb.linearVelocity.sqrMagnitude < 0.0001f;
                if (dice.isLanded && still)
                {
                    stable += Time.deltaTime;
                    if (stable >= 0.6f) { ok = true; break; }
                }
                else stable = 0f;
                timer += Time.deltaTime;
                yield return null;
            }
            if (ok) break;

            Show("Dice fell off, throw again!");
            dice.ResetDice();   // твой же метод
        }

        if (!int.TryParse(dice.diceFaceNumb, out int value) || value < 1 || value > 6)
            value = Random.Range(1, 7);
        result(value);
    }

    IEnumerator MoveTo(int slot, Transform tr, Animator anim, int from, int to)
    {
        if (from == to) yield break;
        CharacterAnimation.SetWalking(anim, true);

        int dir = to > from ? 1 : -1;
        for (int tile = from; tile != to; tile += dir)
        {
            Vector3 a = board.GetPlayerPosition(tile, slot);
            Vector3 b = board.GetPlayerPosition(tile + dir, slot);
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
        Show(winner.name + " wins!");
        yield return new WaitForSeconds(3f);

        var changer = FindFirstObjectByType<SceneChangerScript>();
        if (changer != null) changer.GoToLeaderBoard();
        else SceneManager.LoadScene("Leaderboard");
    }

    void Show(string msg)
    {
        if (infoText != null) infoText.text = msg;
    }
}