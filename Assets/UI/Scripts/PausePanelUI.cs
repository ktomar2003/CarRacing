using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PausePanelUI : MonoBehaviour
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;

    private void Start()
    {
        resumeButton.onClick.AddListener(ResumeGame);
        restartButton.onClick.AddListener(RestartGame);
    }

    public void TogglePause()
    {
        bool isActive = gameObject.activeSelf;
        gameObject.SetActive(!isActive);

        Time.timeScale = isActive ? 1f : 0f;
    }

    private void ResumeGame()
    {
        gameObject.SetActive(false);
        Time.timeScale = 1f;
    }

    private void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameScene 1");
    }
}
