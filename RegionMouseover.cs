using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;
using System.Threading.Tasks;

public class RegionMouseover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Image selectedImage;
    private Color initialColor;
    private RectTransform rectTransform;
    private Vector2 originalAnchorMin;
    private Vector2 originalAnchorMax;
    private Vector2 originalOffsetMin;
    private Vector2 originalOffsetMax;
    private float TweenTime = 0.2f;
    private GameObject rcBlocker;

    bool lockRegionFocus = false;
    [SerializeField] SubMenuNav subMenuNav;

    private void OnEnable()
    {
        Actions.OnSubMenuNavCancelClicked += HandleCancelEvent;
    }

    private void OnDisable()
    {
        Actions.OnSubMenuNavCancelClicked -= HandleCancelEvent;
    }

    void Start()
    {
        subMenuNav.gameObject.SetActive(false);
        rcBlocker = GetComponentInChildren<RaycastBlocker>().gameObject;
        rcBlocker.SetActive(false);
        selectedImage = GetComponent<Image>();
        initialColor = selectedImage.color;
        selectedImage.color = Color.clear;
        rectTransform = GetComponent<RectTransform>();
        originalAnchorMin = rectTransform.anchorMin;
        originalAnchorMax = rectTransform.anchorMax;
        originalOffsetMin = rectTransform.offsetMin;
        originalOffsetMax = rectTransform.offsetMax;

    }

    public void StretchToFullScreen()
    {
        rectTransform.DOAnchorMin(Vector2.zero, TweenTime).SetEase(Ease.InOutQuad);
        rectTransform.DOAnchorMax(Vector2.one, TweenTime).SetEase(Ease.InOutQuad);

        DOTween.To(() => rectTransform.offsetMin, x => rectTransform.offsetMin = x, Vector2.zero, TweenTime).SetEase(Ease.InOutQuad);
        DOTween.To(() => rectTransform.offsetMax, x => rectTransform.offsetMax = x, Vector2.zero, TweenTime).SetEase(Ease.InOutQuad);
    }

    public void RevertToOriginalSize()
    {
        rectTransform.DOAnchorMin(originalAnchorMin, TweenTime).SetEase(Ease.InOutQuad);
        rectTransform.DOAnchorMax(originalAnchorMax, TweenTime).SetEase(Ease.InOutQuad);

        DOTween.To(() => rectTransform.offsetMin, x => rectTransform.offsetMin = x, originalOffsetMin, TweenTime).SetEase(Ease.InOutQuad);
        DOTween.To(() => rectTransform.offsetMax, x => rectTransform.offsetMax = x, originalOffsetMax, TweenTime).SetEase(Ease.InOutQuad);
    }

    public void HandleClickEvent()
    {
        rcBlocker.SetActive(true);
        transform.SetAsLastSibling();
        StretchToFullScreen();
        lockRegionFocus = true;
        subMenuNav.gameObject.SetActive(true);
    }

    public async void HandleCancelEvent()
    {
        RevertToOriginalSize();
        await Task.Delay((int)(TweenTime * 1000));
        rcBlocker.SetActive(false);

        lockRegionFocus = false;
        subMenuNav.gameObject.SetActive(false);
        //call once to disable to highlight as if mouse had left
        OnPointerExit(null);
    }

    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        selectedImage.color = initialColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!lockRegionFocus)
        {
            selectedImage.color = Color.clear;
        }
    }
}
