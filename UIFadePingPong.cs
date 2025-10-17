using UnityEngine;
using UnityEngine.UI;

public class UIFadePingPong : MonoBehaviour
{
    private Image targetImage; // Assign in inspector
    [SerializeField] private float rampSpeed = 1f; // Speed of fade
    [SerializeField, Range(0f, 1f)] private float minAlpha = 0.25f; // Minimum transparency

    private void Awake()
    {
        targetImage = GetComponent<Image>();
    }
    private void Update()
    {
        if (targetImage == null) return;

        // PingPong returns a value that bounces between 0 and 1
        float pingPong = Mathf.PingPong(Time.time * rampSpeed, 1f);

        // Scale it between minAlpha and 1.0
        float alpha = Mathf.Lerp(minAlpha, 1f, pingPong);

        Color currentColor = targetImage.color;
        currentColor.a = alpha;
        targetImage.color = currentColor;
    }
}