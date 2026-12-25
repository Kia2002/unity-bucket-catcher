using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    public FruitSpawner spawner;

    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text levelTransitionText;
    public GameObject gameFinishedPanel;
    public GameObject levelTransitionPanel;
    public GameObject levelPassedPanel;
    public GameObject levelFailedPanel;

    public float levelDuration = 60f;
    public int[] scoreGoals = new int[4] { 10, 30, 50, 80 };

    private int currentLevel = 0;
    private float timer;
    private bool levelActive = false;

    public Bucket bucket;

    void Start()
    {
        if (spawner == null)
            spawner = FindObjectOfType<FruitSpawner>();

        if (bucket == null)
            bucket = FindObjectOfType<Bucket>();

        Time.timeScale = 1f; 
        StartCoroutine(ShowLevelIntro());
    }

    private IEnumerator ShowLevelIntro()
    {
        if (currentLevel >= scoreGoals.Length)
        {
            ShowGameFinishedPanel();
            yield break;
        }

        levelTransitionPanel.SetActive(true);
        levelPassedPanel.SetActive(false);
        levelFailedPanel.SetActive(false);

        levelTransitionText.text = "Level " + (currentLevel + 1) + "\nCilj: " + scoreGoals[currentLevel] + " poena";

        yield return new WaitForSeconds(3f);

        StartLevel();
    }

    void Update()
    {
        if (!levelActive)
            return;

        timer -= Time.deltaTime;
        timerText.text = "Time: " + Mathf.Ceil(timer).ToString();

        int playerScore = bucket != null ? bucket.Score : 0;
        scoreText.text = "Score: " + playerScore;

        if (timer <= 0)
        {
            EndLevel();
        }
    }

    public void StartLevel()
    {
        levelTransitionPanel.SetActive(false);

        timer = levelDuration;

        levelActive = true;
        spawner.StartSpawning();
    }

    void EndLevel()
    {
        levelActive = false;
        spawner.StopSpawning();

        int playerScore = bucket != null ? bucket.Score : 0;
        Debug.Log("EndLevel called. Score: " + playerScore + " Goal: " + scoreGoals[currentLevel]);

        if (playerScore >= scoreGoals[currentLevel])
            ShowLevelPassedPanel();
        else
            ShowLevelFailedPanel();
    }

    public void ShowLevelPassedPanel()
    {
        levelPassedPanel.SetActive(true);
        levelFailedPanel.SetActive(false);
        Time.timeScale = 0f;  
    }

    public void ShowLevelFailedPanel()
    {
        levelFailedPanel.SetActive(true);
        levelPassedPanel.SetActive(false);
        Time.timeScale = 0f;  
    }

    public void NextLevel()
    {
        if (currentLevel < scoreGoals.Length - 1)
        {
            currentLevel++;
            Time.timeScale = 1f; 
            StartCoroutine(ShowLevelIntro());
        }
        else
        {
            ShowGameFinishedPanel();
        }
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ShowGameFinishedPanel()
    {
        Time.timeScale = 1f; 
        levelActive = false;
        spawner.StopSpawning();

        levelPassedPanel.SetActive(false);
        levelFailedPanel.SetActive(false);
        levelTransitionPanel.SetActive(false);
        gameFinishedPanel.SetActive(true);
        Debug.Log("Igra završena!");
    }

    public void ExitGame()
    {
        Debug.Log("Izlaz iz igre!");
        Application.Quit();
    }
}
