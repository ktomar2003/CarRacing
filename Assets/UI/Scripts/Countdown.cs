using System;
using System.Collections;
using UnityEngine;
using TMPro;

public class Countdown : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField, Tooltip("Only assign 3 light objects.")]
    private GameObject[] lights = new GameObject[3];
    [SerializeField] private float delayBetweenCounts = 1f;

    public event Action OnCountdownComplete;

    public void StartCountdown()
    {
        StartCoroutine(CountdownRoutine());
    }

    private IEnumerator CountdownRoutine()
    {
        for (int i = 3; i > 0; i--)
        {
            countdownText.text = i.ToString();

            if (i == 2)
            {
                lights[2].SetActive(false);
            }
            else if (i == 1)
            {
                lights[1].SetActive(false);
            }

            yield return new WaitForSeconds(delayBetweenCounts);
        }

        foreach (GameObject light in lights)
        {
            light.SetActive(true);
        }

        countdownText.text = "GO!";
        yield return new WaitForSeconds(0.5f);
        countdownText.gameObject.SetActive(false);

        OnCountdownComplete?.Invoke();
    }

    // void Start()
    // {
    //     StartGame.SetActive(true);
    //     StartCoroutine(StartTimer());
    // }

    // IEnumerator StartTimer()
    // {
    //     while (remainingTime >= 0)
    //     {
    //         if (remainingTime != 0)
    //             StartTimerText.text = "Game Starts in: " + remainingTime.ToString();
    //         else
    //             StartTimerText.text = "Go";
    //         remainingTime--;
    //         yield return new WaitForSeconds(1.0f);
    //     }
    //     StartGame.SetActive(false);
    //     foreach (var element in carsIcar)
    //     {
    //         element.isCarStared = true;
    //     }
    // }
}
