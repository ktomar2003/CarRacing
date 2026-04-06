using UnityEngine;
using TMPro;

public class TutorialUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tutorialText;
    private bool isTutorialActive = true;

    void Start()
    {
        tutorialText.gameObject.SetActive(!isTutorialActive);
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            isTutorialActive = !isTutorialActive;
            tutorialText.gameObject.SetActive(isTutorialActive);
        }
    }
}
