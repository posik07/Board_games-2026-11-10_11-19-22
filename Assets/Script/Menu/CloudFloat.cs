using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class CloudFloat : MonoBehaviour
{
    [Header("Apakš-lēja")]
    [SerializeField] private float amplitudeY = 15f;
    [SerializeField] private float speedY = 0.5f;

    [Header("Kreiso-labo")]
    [SerializeField] private float amplitudeX = 30f;
    [SerializeField] private float speedX = 0.2f;

    [Header("Random")]
    [SerializeField] private bool randomize = true;

    private RectTransform rect;
    private Vector2 startPos;
    private float offsetX;
    private float offsetY;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    void Start()
    {
        startPos = rect.anchoredPosition;

        if (randomize)
        {
            offsetX = Random.Range(0f, 100f);
            offsetY = Random.Range(0f, 100f);
            speedX *= Random.Range(0.7f, 1.3f);
            speedY *= Random.Range(0.7f, 1.3f);
            amplitudeY *= Random.Range(0.7f, 1.3f);
            amplitudeX *= Random.Range(0.7f, 1.3f);
        }
    }

    void Update()
    {
        float x = Mathf.Sin(Time.time * speedX + offsetX) * amplitudeX;
        float y = Mathf.Sin(Time.time * speedY + offsetY) * amplitudeY;

        rect.anchoredPosition = startPos + new Vector2(x, y);
    }
}