using TMPro;
using UnityEngine;

public class gameTimer : MonoBehaviour
{
    public TextMeshProUGUI timer_txt;
    public GameObject gameOverPanel;
    public AudioSource bgMusic;
    public float timeLeft = 30f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1;
        gameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (timeLeft <= 0) return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0)
        {
            timeLeft = 0;
            Time.timeScale = 0;
            bgMusic.Stop();
            gameOverPanel.SetActive(true);
        }

        timer_txt.text = "TIME " + Mathf.CeilToInt(timeLeft);
    }
}
