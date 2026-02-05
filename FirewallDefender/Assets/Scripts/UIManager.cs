using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Text References")]
    public TMP_Text scoreText;
    public TMP_Text healthText;

    [Header("Panels")]
    public GameObject gameOverPanel;
    public GameObject startPanel;

    private void Start()
    {
        HideGameOver();
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }
    }

    public void UpdateHealth(int current, int max)
    {
        if (healthText != null)
        {
            healthText.text = $"Health: {current}/{max}";
        }
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void HideGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public void ShowStart()
    {
        if (startPanel != null)
        {
            startPanel.SetActive(true);
        }
    }

    public void HideStart()
    {
        if (startPanel != null)
        {
            startPanel.SetActive(false);
        }
    }
}