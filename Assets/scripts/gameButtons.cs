using UnityEngine;
using UnityEngine.SceneManagement;

public class gameButtons : MonoBehaviour
{
    // used by "Start Game", "Try Again" and "Play Again"
    public void PlayGame()
    {
        Time.timeScale = 1;
        score.score_val = 0;
        SceneManager.LoadScene("SampleScene");
    }
}
