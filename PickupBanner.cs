using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
//using UnityEngine.UIElements;

public class PickupBanner : MonoBehaviour
{

    public Image iconDisplay;
    public TextMeshProUGUI itemName;
    public TextMeshProUGUI currentQTY;
    public TextMeshProUGUI addQTY;
    private int additional;
    private CollectibleType currentItem;
    Animator anim;
    float onTimer;
    float lifetime = 3f;
    bool isOn;
    int currentLinePosition;
    List<Animator> compAnims = new List<Animator>();
    PickupDisplay parentDisplay;
    float elapsedTransitionTime;
    RectTransform rect;
    Vector2 startPos;
    Vector2 endPos;
    float newScale;
    float transitionTime = .3f;
    

    // Start is called before the first frame update
    void Start()
    {
        rect = GetComponent<RectTransform>();   
        anim = GetComponent<Animator>();
        isOn = false;
        foreach (Animator animator in transform.GetComponentsInChildren<Animator>())
        {
            compAnims.Add(animator);
            TurnOnOffBanner();
        }
        iconDisplay = transform.GetChild(0).GetComponent<Image>();
        itemName = transform.GetChild(1).GetComponent<TextMeshProUGUI>();
        currentQTY = transform.GetChild(2).GetComponent<TextMeshProUGUI>(); 
        addQTY = transform.GetChild(3).GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isOn) {onTimer += Time.deltaTime;}
        
        if (onTimer > lifetime) 
        {
            isOn = false; 
            TurnOnOffBanner(); 
            parentDisplay.shownBanners--; 
            onTimer = 0;
            currentLinePosition = 0;
            additional = 0;
            currentItem = CollectibleType.None;
        }
        if (elapsedTransitionTime < 3)
        {
            elapsedTransitionTime += Time.deltaTime;
            SmoothTransitionPosition(elapsedTransitionTime / transitionTime);
        }

    }
    public void UpdatePosition(int targetPositionNumber, Vector3 location, bool resetTimer)
    {
        //If off or last banner showing
        if ((!isOn) || (isOn && currentLinePosition == 3))  
        { 
            rect.anchoredPosition = new Vector2(0, 0); 
        } 
        if (resetTimer)
        {
            isOn = true;
            onTimer = 0;
            StartCoroutine("BounceTime");
        }
        //if resetTimer param was true, this always turns animators on
        TurnOnOffBanner();

        currentLinePosition = targetPositionNumber;
        startPos = rect.anchoredPosition;
        endPos = new Vector2(location.x, location.y);
        newScale = location.z;
        elapsedTransitionTime = 0;
    }

    public void UpdateContents(CollectibleType type, int add)
    {
        additional += add;
        string displayCurrentQTY = " ";
        string displayName = " ";

        switch (type)
        {
            case CollectibleType.Gold:
                currentItem = CollectibleType.Gold;
                iconDisplay.sprite = parentDisplay.GetItemIcon(0);
                displayCurrentQTY = HeroDataManager.goldTotal.ToString();
                displayName = "Gold ";
                break;
            case CollectibleType.SpiritShard:
                currentItem = CollectibleType.SpiritShard;
                iconDisplay.sprite = parentDisplay.GetItemIcon(1);
                displayCurrentQTY = HeroDataManager.spiritShardTotal.ToString();
                displayName = "Spirit ";
                break;
            case CollectibleType.Seal:
                currentItem = CollectibleType.Seal;
                iconDisplay.sprite = parentDisplay.GetItemIcon(2);
                displayCurrentQTY = HeroDataManager.sealTotal.ToString();
                displayName = "Seals ";
                break;
            case CollectibleType.Key:
                currentItem = CollectibleType.Key;
                iconDisplay.sprite = parentDisplay.GetItemIcon(3);
                displayCurrentQTY = HeroDataManager.keys.ToString();
                displayName = "Keys ";
                break;
            ///JUST FOR DEBUGGING//////
            case CollectibleType.STRBuff:
                currentItem = CollectibleType.STRBuff;
                iconDisplay.sprite = parentDisplay.GetItemIcon(3);
                displayCurrentQTY = "15";
                displayName = "Chkn ";
                break;
            case CollectibleType.Crystal:
                currentItem = CollectibleType.Crystal;
                iconDisplay.sprite = parentDisplay.GetItemIcon(4);
                displayCurrentQTY = "200";
                displayName = "Crys ";
                break;
                ////////////////////////////
        }
        
        itemName.text = displayName;
        currentQTY.text = displayCurrentQTY;
        addQTY.text = "+"+ additional.ToString();
    }

    void TurnOnOffBanner()
    {
        anim.SetBool("on", isOn);
        foreach (Animator animator in transform.GetComponentsInChildren<Animator>())
        {
            animator.SetBool("on", isOn);
        }
    }

    public bool isActive()
    {
        return isOn;
    }
    public int CurrentPosition()
    {
        return currentLinePosition;
    }
    public int CurrentAddQTY()
    {
        return additional;
    }
    public void SetPickupDisplay(PickupDisplay parent)
    {
        parentDisplay = parent;
    }
    public CollectibleType currentItemType()
    {
        return currentItem;
    }
    private void SmoothTransitionPosition(float normalizedTime)
    {
        float t = Mathf.Clamp01(normalizedTime);
        t = Mathf.SmoothStep(0, 1, t); // Smooth easing
        rect.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
        rect.localScale = new Vector3(newScale, newScale, newScale);
    }

    IEnumerator BounceTime()
    {
        float bounceDuration = .25f;
        float maxScale = 1.5f;
        float originalScale = 1f;
        float elapsedTime = 0f;
        addQTY.transform.localScale = new Vector3(maxScale, maxScale, maxScale);
        while (elapsedTime < bounceDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / (bounceDuration);
            float scale = Mathf.Lerp(maxScale, originalScale, t);
            addQTY.transform.localScale = new Vector3(scale, scale, scale);
            yield return null;
        }
    }
}
