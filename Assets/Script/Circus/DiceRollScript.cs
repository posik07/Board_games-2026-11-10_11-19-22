using UnityEngine;

public class DiceRollScript : MonoBehaviour
{
    Rigidbody rb;
    Vector3 pos;
    [SerializeField] private float maxRandForce, startRollingForce;

    public string diceFaceNumb;
    public bool isLanded = false;
    public bool firstThrow = false;

    public bool canThrow = true;   // CircusGame разрешает бросок только в нужный момент
    public int rollCount = 0;      // сколько раз кубик бросили (по нему игра узнаёт о броске)

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        pos = transform.position;
        transform.rotation = Random.rotation;
    }

    void Update()
    {
        if (rb == null || !canThrow || Time.timeScale == 0f) return;
        if (!Input.GetMouseButtonDown(0)) return;

        Camera cam = Camera.main;
        if (cam == null) cam = FindFirstObjectByType<Camera>();
        if (cam == null) return;

        // RaycastAll: перед кубиком могут стоять триггеры (грани) - их пропускаем
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        foreach (RaycastHit hit in Physics.RaycastAll(ray, 100f))
        {
            if (hit.collider != null && hit.collider.transform.IsChildOf(transform))
            {
                Roll();
                return;
            }
        }
    }

    // Публичный: можно вызывать и кнопкой
    public void Roll()
    {
        if (rb == null || !canThrow) return;

        firstThrow = true;
        isLanded = false;
        diceFaceNumb = "?";
        rollCount++;

        rb.isKinematic = false;
        transform.rotation = Random.rotation;
        rb.AddForce(Vector3.up * Random.Range(800f, Mathf.Max(startRollingForce, 1000f)));
        rb.AddTorque(
            Random.Range(0f, maxRandForce),
            Random.Range(0f, maxRandForce),
            Random.Range(0f, maxRandForce));
    }

    public void ResetDice()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        rb.isKinematic = true;
        firstThrow = false;
        isLanded = false;
        transform.position = pos;
        transform.rotation = Random.rotation;
    }
}
