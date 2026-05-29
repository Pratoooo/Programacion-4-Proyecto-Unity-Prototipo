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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeSlider.maxValue = 30f;
        timeSlider.value = 30f;
        restartButton.SetActive(false);

    }

    // Update is called once per frame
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
                timeRemaining = 0;
                isGameOver = true;
                restartButton.SetActive(true);
            }
        }

    }
    public void AddScore(int points)
    {
        currentScore += points;
        scoreText.text = "SCORE: " + currentScore.ToString("D3");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
