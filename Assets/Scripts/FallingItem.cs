using UnityEngine;

public class FallingItem : MonoBehaviour
{
    public float fallSpeed = 5f;
    public int scoreValue = 10;
    public bool isBomb = false;

    private UIManager uiManager;

    void Start()
    {
        uiManager = Object.FindFirstObjectByType<UIManager>();

        // Se destruye automáticamente a los 5 segundos para no acumular basura
        Destroy(gameObject, 5f);
    }

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (uiManager != null)
            {
                if (isBomb)
                {
                    uiManager.AddScore(-20);
                }
                else
                {
                    uiManager.AddScore(scoreValue);
                }
            }
            Destroy(gameObject);
        }
    }
}