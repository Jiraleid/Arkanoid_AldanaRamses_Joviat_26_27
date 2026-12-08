using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject ball;
    public BrickManager brickManager;
    public TextMeshProUGUI scoreText;
    private int bricksBreaks = 0;
    private int Total_score = 0;
    public int numLifes = 3;
    
    public TextMeshProUGUI  numLifesText;
    public GameObject panelWin;
    public GameObject panelLose;
    public GameObject mainMenuPanel;
    public TextMeshProUGUI bestScoreText;
    public GameObject player;
    public GameObject brickManagerObject;

    private int bestScore = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        panelWin.SetActive(false);
        panelLose.SetActive(false);

        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        
        if (SceneManager.GetActiveScene().name == "GameSceneLevel2")
        {
            Total_score = PlayerPrefs.GetInt("LevelScore", 0);
            numLifes = PlayerPrefs.GetInt("LevelLives", 3);
        }
        
        bestScoreText.text = "Best Score: " + bestScore;

        player.SetActive(false);
        ball.SetActive(false);
        brickManagerObject.SetActive(false);

        numLifesText.SetText("Lifes: " + numLifes);
        scoreText.SetText("Score: " + Total_score);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void BreakBrick()
    {
        bricksBreaks++;
        if (bricksBreaks >= brickManager.GetTotalBricks())
        {
            Debug.Log("Win");
            panelWin.SetActive(true);

            Ball[] balls = FindObjectsByType<Ball>(FindObjectsSortMode.None);

            foreach (Ball b in balls)
            {
                Destroy(b.gameObject);
            }
        }
    }
    
    public void AddScore(int score)
    {
        Total_score += score;

        if (Total_score > bestScore)
        {
            bestScore = Total_score;

            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save();

            bestScoreText.text = "Best Score: " + bestScore;
        }

        scoreText.text = "Score: " + Total_score;
    }

    public void NextLevel()
    {
        PlayerPrefs.SetInt("LevelScore", Total_score);
        PlayerPrefs.SetInt("LevelLives", numLifes);

        SceneManager.LoadScene("GameSceneLevel2");
    }



    public void LifeManager()
    {
        Debug.Log("LifeManager");
        numLifes--;
        numLifesText.text = "Lifes: " + numLifes;
        if (numLifes <= 0)
        {
            Destroy(ball);
            panelLose.SetActive(true);
        }
    }
    public void StartGame()
    {
        mainMenuPanel.SetActive(false);

        player.SetActive(true);
        ball.SetActive(true);
        brickManagerObject.SetActive(true);
        ball.GetComponent<Ball>().PushBall();
    }

    public void AddLife()
    {
        numLifes++;

        numLifesText.text = "Lifes: " + numLifes;
    }
    public void RestartGame()
    {
        PlayerPrefs.DeleteKey("LevelScore");
        PlayerPrefs.DeleteKey("LevelLives");

        SceneManager.LoadScene("GameScene");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("GameScene");
    }
    public void FinishGame()
    {
        PlayerPrefs.DeleteKey("LevelScore");
        PlayerPrefs.DeleteKey("LevelLives");

        SceneManager.LoadScene("GameScene");
    }
}
