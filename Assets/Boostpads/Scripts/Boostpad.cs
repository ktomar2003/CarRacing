using System.Collections;
using UnityEngine;

public class Boostpad : MonoBehaviour
{
    // [SerializeField] private float boostMultiplier = 4f;
    // [SerializeField] private float boostDuration = 2f;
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
        //     activeBoostCoroutine = StartCoroutine(ApplySpeedBoost(boostMultiplier, boostDuration));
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
            postProcessing.SetVignetteColor(Color.green);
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
