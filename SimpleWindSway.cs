using UnityEngine;

public class SimpleWindSway : MonoBehaviour
{
    [Header("Wind Sway Settings")]
    [Tooltip("Speed of the sway animation (higher = faster)")]
    public float swaySpeed = 1f;

    [Tooltip("Maximum sway angle in degrees")]
    public float swayAmount = 5f;

    [Tooltip("Optional offset to desync multiple objects. If zero, randomized at start.")]
    public float swayOffset = 0f;

    [Header("Axes to Sway")]
    public bool swayX = false;
    public bool swayY = true;
    public bool swayZ = false;

    [Header("Perlin Noise")]
    [Tooltip("Use Perlin noise instead of sine wave for more natural gusty movement.")]
    public bool usePerlinNoise = false;

    private Quaternion initialRotation;
    private float perlinSeed;

    void Start()
    {
        initialRotation = transform.localRotation;

        if (swayOffset == 0f)
            swayOffset = Random.Range(0f, 100f);

        perlinSeed = Random.Range(0f, 100f);
    }

    void Update()
    {
        float swayValue;

        if (usePerlinNoise)
        {
            // Perlin time offset to keep it moving steadily
            float perlinTime = (Time.time * swaySpeed * 0.1f) + swayOffset;
            swayValue = (Mathf.PerlinNoise(perlinSeed, perlinTime) - 0.5f) * 2f * swayAmount;
        }
        else
        {
            swayValue = Mathf.Sin((Time.time + swayOffset) * swaySpeed) * swayAmount;
        }

        Vector3 swayAngles = new Vector3(
            swayX ? swayValue : 0f,
            swayY ? swayValue : 0f,
            swayZ ? swayValue : 0f
        );

        transform.localRotation = initialRotation * Quaternion.Euler(swayAngles);
    }
}
