using UnityEngine;
using TMPro; 
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI Elements (TextMeshPro)")]
    public GameObject endScreen;
    public TMP_Text statusText;    
    public TMP_Text timeText;      

    private float startTime;
    private bool isGameOver = false;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    void Start()
    {
        startTime = Time.time;
        if (endScreen != null) endScreen.SetActive(false);
        Time.timeScale = 1f; 
    }

    public void Victory()
    {
        if (isGameOver) return;
        isGameOver = true;
        ShowEndScreen("YOU WIN!");
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        ShowEndScreen("GAME OVER");
    }

    void ShowEndScreen(string message)
    {
        if (endScreen == null) return;

        endScreen.SetActive(true);
        statusText.text = message;

        float t = Time.time - startTime;
        string minutes = ((int)t / 60).ToString("00");
        string seconds = (t % 60).ToString("00.00");
        timeText.text = "Time: " + minutes + ":" + seconds;

        Time.timeScale = 0f; 
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}