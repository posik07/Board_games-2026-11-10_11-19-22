using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeScript : MonoBehaviour
{
    Image img;

    void Awake()
    {
        img = GetComponent<Image>();
        SetAlpha(1f);                  // сцена начинается с чёрного экрана
        img.raycastTarget = true;
    }

    void Start()
    {
        StartCoroutine(FadeIn(0.5f));
    }

    void SetAlpha(float a)
    {
        Color c = img.color;
        c.a = a;
        img.color = c;
    }

    float Step()
    {
        // ограничиваем шаг, чтобы лаг загрузки не "съедал" анимацию
        return Mathf.Min(Time.unscaledDeltaTime, 0.033f);
    }

    
    public IEnumerator FadeIn(float duration)
    {
        img.raycastTarget = true;
        SetAlpha(1f);

        
        yield return null;
        yield return null;

        for (float t = 0f; t < duration; t += Step())
        {
            SetAlpha(1f - t / duration);
            yield return null;
        }
        SetAlpha(0f);
        img.raycastTarget = false;
    }

    
    public IEnumerator FadeOut(float duration)
    {
        img.raycastTarget = true;
        for (float t = 0f; t < duration; t += Step())
        {
            SetAlpha(t / duration);
            yield return null;
        }
        SetAlpha(1f);
    }
}