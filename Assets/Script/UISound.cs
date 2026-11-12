using UnityEngine;

public class UISound : MonoBehaviour
{
    public void Hover() { if (SoundEffectsScript.Instance != null) SoundEffectsScript.Instance.Hover(); }
    public void Click() { if (SoundEffectsScript.Instance != null) SoundEffectsScript.Instance.Click(); }
    public void OnDice() { if (SoundEffectsScript.Instance != null) SoundEffectsScript.Instance.OnDice(); }
}