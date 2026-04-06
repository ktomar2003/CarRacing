using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PostProcessing : MonoBehaviour
{
    private Volume postProcessingVolume;
    private Vignette vignette;

    void Start()
    {
        postProcessingVolume = GetComponent<Volume>();

        if (postProcessingVolume == null)
        {
            Debug.LogError("No Volume component found on this GameObject.");
            return;
        }

        if (postProcessingVolume.profile == null)
        {
            Debug.LogError("No Volume Profile assigned to the Volume component.");
            return;
        }

        // Clone the profile to avoid modifying the original asset
        postProcessingVolume.profile = Instantiate(postProcessingVolume.profile);

        if (postProcessingVolume.profile.TryGet(out vignette))
        {
            Debug.Log("Vignette component found.");
        }
        else
        {
            Debug.LogError("Vignette is not enabled in the Post-Processing Volume profile.");
        }
    }

    /// <summary>
    /// Enables or disables the vignette effect.
    /// </summary>
    /// <param name="isEnabled">True to enable, False to disable.</param>
    public void SetVignetteActive(bool isEnabled)
    {
        vignette.active = isEnabled;
    }

    /// <summary>
    /// Sets the intensity of the vignette.
    /// </summary>
    /// <param name="intensity">Intensity value (0 to 1).</param>
    public void SetVignetteIntensity(float intensity)
    {
        vignette.intensity.Override(Mathf.Clamp01(intensity));
    }

    /// <summary>
    /// Sets the color of the vignette.
    /// </summary>
    /// <param name="color">Color to set.</param>
    public void SetVignetteColor(Color color)
    {
        vignette.color.Override(color);
    }
}
