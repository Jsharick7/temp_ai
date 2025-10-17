using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeroHealthBar : MonoBehaviour
{
    private HeroHealth heroHealthComponent;
    private Slider slider;
    private int maxHealth;

    void Awake()
    {
        heroHealthComponent = GameObject.FindWithTag("Player").GetComponent<HeroHealth>();
        heroHealthComponent.HeroHealthUpdated += OnHeroHealthUpdated;
        heroHealthComponent.AssignHealthBar(this);
        maxHealth = heroHealthComponent.GetMaxHealth();
        slider = GetComponent<Slider>();
        slider.maxValue = maxHealth;
        slider.value = maxHealth;
    }

    private void OnHeroHealthUpdated(int amount)
    {
            slider.value = amount;
    }

    public void UpdateBarValues(int currentHealth, int newMaxHealth)
    {        
        maxHealth = newMaxHealth;
        slider.maxValue = maxHealth;
        slider.value = currentHealth;
    }
}
