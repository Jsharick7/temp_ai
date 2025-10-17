using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using Unity.Netcode;
using static CharacterData;

public class HeroControllerManager : NetworkBehaviour
{
    [SerializeField] GameObject SFXPlayerObj;
    private UIManager uiManager;
    HeroStats heroStats;
    HeroHealth healthScript;

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            // Initialize client-side references on the owning client
            uiManager = GameObject.FindGameObjectWithTag("UIManager")?.GetComponent<UIManager>();
            if (uiManager == null)
            {
                Debug.LogWarning("UIManager not found on owning client.");
            }
        }
    }

    void Start()
    {
        // Server and client initialization
        heroStats = GetComponent<HeroStats>();
        healthScript = GetComponent<HeroHealth>();
    }

    [ServerRpc(RequireOwnership = true)]
    public void ReceiveCollectibleServerRpc(CollectibleType type, int qty)
    {
        // Server-side logic
        uiManagerDisplayItemClientRpc(type, qty); // Update UI on owning client

        switch (type)
        {
            case CollectibleType.Gold:
                UpdateGoldServerRpc(qty);
                break;
            case CollectibleType.SpiritShard:
                UpdateSpiritShardsServerRpc(qty);
                break;
            case CollectibleType.Seal:
                UpdateSealsServerRpc(qty);
                break;
            case CollectibleType.HealthPickup:
                if (healthScript != null)
                {
                    healthScript.RecoverHealth(qty); // Assume HeroHealth is networked
                }
                break;
            case CollectibleType.HealthPotion:
                UpdateHealthPotionsServerRpc(qty);
                break;
            case CollectibleType.ManaPotion:
                UpdateManaPotionsServerRpc(qty);
                break;
            case CollectibleType.STRBuff:
                heroStats.IncreaseStat(CharacterData.StatType.Strength, qty);
                break;
            case CollectibleType.INTBuff:
                heroStats.IncreaseStat(CharacterData.StatType.Intelligence, qty);
                break;
            case CollectibleType.CONBuff:
                heroStats.IncreaseStat(CharacterData.StatType.Constitution, qty);
                break;
            case CollectibleType.AGIBuff:
                heroStats.IncreaseStat(CharacterData.StatType.Agility, qty);
                break;
            case CollectibleType.LUCKBuff:
                heroStats.IncreaseStat(CharacterData.StatType.Luck, qty);
                break;
            case CollectibleType.DEFBuff:
                heroStats.IncreaseAttribute(CharacterData.AttributeType.Defense, qty);
                break;
            case CollectibleType.StatPointBuff:
                UpdateStatPointsServerRpc(qty);
                break;
        }
    }

    [ServerRpc(RequireOwnership = true)]
    private void UpdateGoldServerRpc(int gold)
    {
        HeroDataManager.goldTotal += gold;
    }

    [ServerRpc(RequireOwnership = true)]
    private void UpdateSpiritShardsServerRpc(int ss)
    {
        HeroDataManager.spiritShardTotal += ss;
    }

    [ServerRpc(RequireOwnership = true)]
    private void UpdateSealsServerRpc(int seals)
    {
        HeroDataManager.sealTotal += seals;
    }

    [ServerRpc(RequireOwnership = true)]
    private void UpdateHealthPotionsServerRpc(int qty)
    {
        HeroDataManager.healthPotions = HeroDataManager.CheckMax(HeroDataManager.healthPotions + qty);
    }

    [ServerRpc(RequireOwnership = true)]
    private void UpdateManaPotionsServerRpc(int qty)
    {
        HeroDataManager.manaPotions = HeroDataManager.CheckMax(HeroDataManager.manaPotions + qty);
    }

    [ServerRpc(RequireOwnership = true)]
    private void UpdateStatPointsServerRpc(int qty)
    {
        HeroDataManager.heroAbilityPoints += qty;
    }

    [ClientRpc]
    private void uiManagerDisplayItemClientRpc(CollectibleType type, int qty)
    {
        if (IsOwner && uiManager != null)
        {
            uiManager.DisplayItem(type, qty);
        }
    }

    [ServerRpc(RequireOwnership = true)]
    public void FreezeHeroServerRpc(bool on)
    {
        Animator heroAnim = GetComponent<Animator>();
        HeroMove moveScript = GetComponent<HeroMove>();

        if (heroAnim != null)
        {
            float animSpeed = on ? 0 : 1;
            heroAnim.speed = animSpeed;
        }
        if (moveScript != null)
        {
            moveScript.setLockHeroMove(on);
        }
    }
}

public enum CollectibleType
{
    None,
    SpiritShard,
    Gold,
    Seal,
    Crystal,
    Key,
    HealthPickup,
    HealthPotion,
    ManaPotion,
    STRBuff,
    AGIBuff,
    INTBuff,
    CONBuff,
    LUCKBuff,
    StatPointBuff,
    DEFBuff,
}