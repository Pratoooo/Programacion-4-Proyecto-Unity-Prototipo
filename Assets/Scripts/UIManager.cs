using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;
    public Slider timeSlider;
    public GameObject restartButton;

    private float timeRemaining = 30f;
    private int currentScore = 0;
    private bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 1f;
        timeSlider.maxValue = 30f;
        timeSlider.value = 30f;
        restartButton.SetActive(false);
        UpdateScoreUI();
    }

    void Update()
    {
        if (!isGameOver)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                timeText.text = "TIME: " + Mathf.Ceil(timeRemaining).ToString() + " SEC";
                timeSlider.value = timeRemaining;
            }
            else
            {
                // SE QUEDÓ SIN TIEMPO (PERDIÓ)
                timeRemaining = 0;
                timeText.text = "GAME OVER"; // Cambiamos el texto del tiempo por Game Over
                timeSlider.value = 0;
                TerminarJuego();
            }
        }
    }

    public void AddScore(int points)
    {
        if (isGameOver) return;

        currentScore += points;
        UpdateScoreUI();

        // NUEVA REGLA: SI LLEGA A 50 PUNTOS O MÁS, ¡GANA!
        if (currentScore >= 50)
        {
            scoreText.text = "¡GANASTE! (50 PTS)";
            TerminarJuego();
        }
    }

    void UpdateScoreUI()
    {
        scoreText.text = "SCORE: " + currentScore.ToString("D3");
    }

    // Una función interna para no repetir código al pausar
    void TerminarJuego()
    {
        isGameOver = true;
        restartButton.SetActive(true); // Muestra el botón de reiniciar
        Time.timeScale = 0f;           // Pausa el juego por completo
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}