using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CarPosition : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI positionText;
    [SerializeField] private Transform finishLine;

    private List<Transform> raceCars;

    public void Initialize(List<Transform> cars)
    {
        raceCars = cars;
    }

    public void UpdateCarPositions()
    {
        if (raceCars == null || raceCars.Count == 0) return;

        raceCars.Sort((car1, car2) =>
            Vector3.Distance(car1.position, finishLine.position)
            .CompareTo(Vector3.Distance(car2.position, finishLine.position)));

        DisplayCarPositions();
    }

    private void DisplayCarPositions()
    {
        string positions = "";

        for (int i = 0; i < raceCars.Count; i++)
        {
            positions += $"{raceCars.Count - i}: {raceCars[i].name}\n";
        }

        positionText.text = positions;
    }

    private void Update()
    {
        UpdateCarPositions();
    }
}
