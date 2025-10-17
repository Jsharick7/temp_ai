using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UI;
using Unity.VisualScripting;

public class AbilityButton : MonoBehaviour
{
    [SerializeField] UnityEngine.UI.Image _icon;
    [SerializeField] UnityEngine.UI.Image cooldownImage;
    [SerializeField] ParticleSystem cooldownParticle;
    float currentAbilityCooldown;
    float maxAbilityCooldown = 5;
    bool onCooldown = false;

    private void Start()
    {
        currentAbilityCooldown = 5;
        onCooldown = true;
    }
    void Update()
    {
        //cooldownImage.rectTransform.rect.Set(0,0,100, 100*(currentAbilityCooldown/maxAbilityCooldown));
        //cooldownImage.image.height = int(100f * (currentAbilityCooldown / maxAbilityCooldown))
        cooldownImage.rectTransform.sizeDelta = new Vector2 (100, 100 * (currentAbilityCooldown / maxAbilityCooldown));
        if (currentAbilityCooldown > 0 ) 
        { 
            currentAbilityCooldown -= Time.deltaTime; 
        }
        else if (onCooldown) 
        {
            onCooldown = false;
            if(cooldownParticle != null)
            {
                cooldownParticle.Play();
            }
            //Debug.Log("Ability off cooldown");
        }
    }

    public void buttonInit (Sprite icon, float cooldown)
    {
        _icon.sprite = icon;
        maxAbilityCooldown = cooldown;
    }

    public void UseAbility()
    {

        if(!onCooldown)
        {
            Debug.Log("AbilityButton Pressed");
            onCooldown = true;
            currentAbilityCooldown = maxAbilityCooldown;
        }
        else
        {
            Debug.Log("AbilityButton on Cooldown");
        }
    }
}
