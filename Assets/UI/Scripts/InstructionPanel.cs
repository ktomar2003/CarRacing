using UnityEngine;

public class InstructionPanel : MonoBehaviour
{
    [SerializeField] private int blinkCount = 5;
    [SerializeField] private float blinkInterval = 0.33f;

    public float timer = 0f;
    public int toggleCount = 0;

    private void Start()
    {
        StartBlinking();
    }

    private void StartBlinking()
    {
        while (toggleCount < blinkCount * 2)
        {
            timer += Time.deltaTime;

            if (timer >= blinkInterval)
            {
                timer = 0f;
                gameObject.SetActive(!gameObject.activeSelf);
                toggleCount++;

                if (toggleCount >= blinkCount * 2)
                {
                    gameObject.SetActive(true);
                }
            }
        }
    }
}

// using UnityEngine;
// using System.Collections;

// public class InstructionPanel : MonoBehaviour
// {
//     public GameObject targetObject; // The GameObject to toggle
//     public float toggleInterval = 3f; // Interval time in seconds

//     private void Start()
//     {
//         // Start the coroutine to toggle the GameObject
//         StartCoroutine(ToggleObjectAfterInterval());
//     }

//     private IEnumerator ToggleObjectAfterInterval()
//     {
//         // Disable the object initially
//         targetObject.SetActive(false);

//         // Wait for the specified interval
//         yield return new WaitForSeconds(toggleInterval);

//         // Enable the object after the interval
//         targetObject.SetActive(true);

//         // Optionally, wait again and disable it (if you want it to toggle repeatedly)
//         yield return new WaitForSeconds(toggleInterval);
//         targetObject.SetActive(false);
//     }
// }
