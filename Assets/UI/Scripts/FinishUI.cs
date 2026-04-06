using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System;

public class FinishUI : MonoBehaviour
{
    [SerializeField] private GameObject finishPanel;
    [SerializeField] private PausePanelUI pausePanelUI;
    [SerializeField] private TextMeshProUGUI finishPanelText;
    [SerializeField] private Button pauseBtn;
    [SerializeField] private Button restartBtn;
    [SerializeField] private Button quitBtn;

    private void Start()
    {
        finishPanel.SetActive(false);
        pausePanelUI.gameObject.SetActive(false);

        restartBtn.onClick.AddListener(RestartGame);
        quitBtn.onClick.AddListener(QuitGame);

        pauseBtn.onClick.AddListener(PauseGame);
    }

    private void PauseGame()
    {
        if (finishPanel.activeSelf)
        {
            pauseBtn.interactable = false;
        }
        else
        {
            pausePanelUI.gameObject.SetActive(!pausePanelUI.gameObject.activeSelf);
            Time.timeScale = pausePanelUI.gameObject.activeSelf ? 0f : 1f;
        }
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void QuitGame()
    {
        Application.Quit();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && !finishPanel.activeSelf)
        {
            pausePanelUI.TogglePause();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene("GameScene 1");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SetTextPlayerFinalUI();
        }
        else if (other.CompareTag("AI"))
        {
            SetTextAIFinalUI();
        }
        ShowFinishUI();
    }

    private void SetTextPlayerFinalUI()
    {
        finishPanelText.text = "Congratulations!\nYou Won ;)!!!";
    }

    private void SetTextAIFinalUI()
    {
        finishPanelText.text = "Bad Luck!\nYou Lost... :( Try Again!!!";
    }

    private void ShowFinishUI()
    {
        finishPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}
