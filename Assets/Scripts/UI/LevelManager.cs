using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{

    [SerializeField] GameObject LevelCompletePanel;
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text scoreText;

    public void LevelComplete(float score)
    {

        LevelCompletePanel.SetActive(true);

        scoreText.text = "Score : " + score.ToString("F2");
        Time.timeScale = 0f;


    }
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f;
    }

    public void MainMenu()
    {
        //later
    }
}
