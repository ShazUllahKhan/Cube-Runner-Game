using UnityEngine;
using UnityEngine.SceneManagement;
public class gameController : MonoBehaviour
{
    public GameObject gameoverpanel;
    public GameObject TapToStart;
    public GameObject ScoreText;
    private void Start()
    {TapToStart.SetActive(true);
        gameoverpanel.SetActive(false);
        Pause();
        ScoreText.SetActive(false);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            StartGame();
        }
    }
    public void GameOver()
    {ScoreText.SetActive(false);
        gameoverpanel.SetActive(true);
    }
    public void Restart()
    {
        SceneManager.LoadScene("Game");
    }
    public void quit()
    {
        Application.Quit();
    }
public void Pause()
    {
        Time.timeScale=0f;
    }
    public void StartGame()
    {TapToStart.SetActive(false);
        Time.timeScale=1f;
        ScoreText.SetActive(true);

    }}

