using UnityEngine;

public class SideDetectorScript : MonoBehaviour
{
    DiceRollScript diceRollScript;
    Rigidbody diceRb;

    void Awake()
    {
        diceRollScript = FindFirstObjectByType<DiceRollScript>();
        if (diceRollScript != null) diceRb = diceRollScript.GetComponent<Rigidbody>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (diceRollScript == null || diceRb == null)
        {
            Debug.LogError("DiceRollScript not found in the scene.");
            return;
        }

        // раньше требовалась скорость ровно 0, из-за этого число часто не показывалось
        bool still = !diceRb.isKinematic &&
                     diceRb.linearVelocity.sqrMagnitude < 0.0025f &&
                     diceRb.angularVelocity.sqrMagnitude < 0.0025f;

        if (still)
        {
            diceRollScript.isLanded = true;
            diceRollScript.diceFaceNumb = other.name;
        }
        else
        {
            diceRollScript.isLanded = false;
        }
    }
}
