using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

[RequireComponent(typeof(Button), typeof(Image))]
public class AnimatedUIButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private Vector3 originalScale;
    private Vector3 targetScale;
    private Image buttonImage;
    private Color originalColor;
    public Color hoverColor = Color.cyan;
    public float hoverScaleMultiplier = 1.25f;
    public float animationDuration = 0.1f;
    private AudioSource Sound;
    [SerializeField]
    private AudioClip hoverAudio;
    [SerializeField]
    private AudioClip clickAudio;


    void Start()
    {
        Sound  = GetComponent<AudioSource>();
        originalScale = transform.localScale;
        targetScale = originalScale * hoverScaleMultiplier;
        buttonImage = GetComponent<Image>();
        originalColor = buttonImage.color;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        StopAllCoroutines();
        StartCoroutine(ScaleTo(targetScale, animationDuration));
        buttonImage.color = hoverColor;
        Sound.clip = hoverAudio;
        Sound.Play();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StopAllCoroutines();
        StartCoroutine(ScaleTo(originalScale, animationDuration));
        buttonImage.color = originalColor;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        StopAllCoroutines();
        StartCoroutine(ClickAnimation());
        Sound.clip = clickAudio;
        Sound.Play();
    }

    IEnumerator ScaleTo(Vector3 target, float duration)
    {
        Vector3 start = transform.localScale;
        float time = 0;
        while (time < duration)
        {
            transform.localScale = Vector3.Lerp(start, target, time / duration);
            time += Time.unscaledDeltaTime;
            yield return null;
        }
        transform.localScale = target;
    }

    IEnumerator ClickAnimation()
    {
        Vector3 punchScale = originalScale * 1.1f;
        yield return ScaleTo(punchScale, animationDuration / 2);
        yield return ScaleTo(originalScale, animationDuration / 2);
    }
}
