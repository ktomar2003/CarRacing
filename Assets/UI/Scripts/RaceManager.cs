using System.Collections.Generic;
using UnityEngine;

public class RaceManager : MonoBehaviour
{
    [SerializeField] private Countdown countdown;
    [SerializeField] private RaceTimer raceTimer;
    [SerializeField] private CarPosition carPosition;
    [SerializeField] private List<Transform> raceCars;

    private bool raceStarted = false;

    void Start()
    {
        countdown.OnCountdownComplete += StartRace;

        for (int i = 1; i < raceCars.Count; i++)
        {
            if (raceCars[i].TryGetComponent<AICar>(out var aiCar))
            {
                aiCar.enabled = false;
            }
        }

        countdown.StartCountdown();
    }

    private void StartRace()
    {
        raceStarted = true;
        raceTimer.StartTimer();
        carPosition.Initialize(raceCars);

        for (int i = 1; i < raceCars.Count; i++)
        {
            if (raceCars[i].TryGetComponent<AICar>(out var aiCar))
            {
                aiCar.enabled = true;
            }
        }
    }

    void Update()
    {
        if (raceStarted)
        {
            carPosition.UpdateCarPositions();
        }
    }
}
