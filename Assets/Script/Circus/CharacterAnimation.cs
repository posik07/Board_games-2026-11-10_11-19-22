using UnityEngine;

public static class CharacterAnimation
{
    static bool Has(Animator a, string param)
    {
        foreach (var p in a.parameters)
            if (p.name == param && p.type == AnimatorControllerParameterType.Bool) return true;
        return false;
    }

    static string Prefix(Animator a)
    {
        return a.runtimeAnimatorController.name.Replace("Player", "");
    }

    static void PlayState(Animator a, string state)
    {
        string p = Prefix(a);
        string[] names = state == "Idle"
            ? new[] { p + "Idle", p + "IdleF", p + "IdleS" }
            : new[] { p + state };

        foreach (string n in names)
        {
            int hash = Animator.StringToHash(n);
            if (a.HasState(0, hash)) { a.Play(hash, 0, 0f); return; }
        }
        if (state == "Idle") { a.Rebind(); a.Update(0f); }   // вернуться в состояние по умолчанию
    }

    public static void SetWalking(Animator a, bool walking)
    {
        if (a == null) return;
        if (Has(a, "walk"))
        {
            if (Has(a, "hurt")) a.SetBool("hurt", false);
            if (Has(a, "Idle")) a.SetBool("Idle", !walking);
            a.SetBool("walk", walking);
            return;
        }
        PlayState(a, walking ? "Walk" : "Idle");
    }

    public static void Hurt(Animator a)
    {
        if (a == null) return;
        if (Has(a, "hurt")) { a.SetBool("walk", false); a.SetBool("hurt", true); return; }
        PlayState(a, "Hurt");
    }
}