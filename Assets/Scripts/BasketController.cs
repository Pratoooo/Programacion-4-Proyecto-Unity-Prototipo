using UnityEngine;

public class BasketController : MonoBehaviour
{
    public float speed = 12f;
    public float xLimit = 8.5f;
    private float startX;

    void Start()
    {
        // Guarda el X inicial (ej: 305) para limitar desde ahí
        startX = transform.position.x;
    }

    void Update()
    {
        float inputX = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * inputX * speed * Time.deltaTime);

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, startX - xLimit, startX + xLimit);
        transform.position = pos;
    }
}