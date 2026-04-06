using System.Collections;
using UnityEngine;

public class Breakpad : MonoBehaviour
{
    // [SerializeField] private float breakMultiplier = 0.25f;
    // [SerializeField] private float breakDuration = 2f;
    [SerializeField] private PostProcessing postProcessing;

    // private Rigidbody playerCarRB;
    // private Coroutine activeBoostCoroutine;

    private void OnTriggerEnter(Collider other)
    {
        // if (other.TryGetComponent<Rigidbody>(out playerCarRB) && other.gameObject.CompareTag("Player"))
        // {
        //     // Debug.Log($"Rigidbody found on {other.gameObject.name}");

        //     if (activeBoostCoroutine != null)
        //     {
        //         StopCoroutine(activeBoostCoroutine);
        //     }
        //     activeBoostCoroutine = StartCoroutine(ApplySpeedBoost(breakMultiplier, breakDuration));
        // }
        // else
        // {
        //     // Debug.Log($"No Rigidbody found on {other.gameObject.name}");
        // }
        
        if (other.gameObject.CompareTag("Player"))
        {
            postProcessing.SetVignetteActive(true);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            // postProcessing.SetVignetteActive(true);
            postProcessing.SetVignetteIntensity(0.8f);
            postProcessing.SetVignetteColor(Color.red);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
            postProcessing.SetVignetteActive(false);
    }

    // private IEnumerator ApplySpeedBoost(float multiplier, float duration)
    // {
    //     if (playerCarRB != null)
    //     {
    //         Vector3 originalVelocity = playerCarRB.linearVelocity;
    //         playerCarRB.linearVelocity = originalVelocity * multiplier;

    //         yield return new WaitForSeconds(duration);

    //         playerCarRB.linearVelocity = originalVelocity;
    //     }
    // }
}
