using System.Threading.Tasks;
using UnityEngine;

public class SkyboxRotator : MonoBehaviour
{
    [Tooltip("Rotation speed in degrees per second")]
    public float rotationSpeed = 1f;

    private void Update()
    {
        // Check if there is an active skybox material
        if (RenderSettings.skybox != null)
        {
            // The standard Unity skybox shaders use the "_Rotation" property
            float currentRotation = RenderSettings.skybox.GetFloat("_Rotation");
            
            // Slowly rotate it over time
            RenderSettings.skybox.SetFloat("_Rotation", currentRotation + rotationSpeed * Time.deltaTime);
        }
    }
}
