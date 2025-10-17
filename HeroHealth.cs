using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Unity.Netcode;

public class HeroHealth : NetworkBehaviour, IDamageable
{
    Animator anim;
    private NetworkVariable<int> maxHealth = new NetworkVariable<int>(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    private NetworkVariable<int> currentHealth = new NetworkVariable<int>(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    PoolManager objectPool;
    [SerializeField] TextMeshProUGUI currentHealthText;
    string healthTextSTR;
    HeroStats heroStats;
    HeroHealthBar healthBar;

    public event Action<int> HeroHealthUpdated; // Local event for UI updates

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            // Initialize client-side UI using UpdateHealthBarClientRpc
            if (currentHealthText != null || healthBar != null)
            {
                UpdateHealthBarClientRpc(currentHealth.Value, maxHealth.Value);
            }
        }
    }

    private void Start()
    {
        anim = GetComponent<Animator>();
        objectPool = GameObject.FindGameObjectWithTag("PoolManager")?.GetComponent<PoolManager>();
        heroStats = GetComponent<HeroStats>();
        if (IsServer)
            UpdateMaxHealthServerRpc();
    }

    [ServerRpc(RequireOwnership = true)]
    private void UpdateMaxHealthServerRpc()
    {
        if (heroStats != null)
        {
            maxHealth.Value = heroStats.GetAttribute(CharacterData.AttributeType.Health) * 10;
            currentHealth.Value = maxHealth.Value;
        }
    }

    public void TakeDamage(int damage, bool isCrit, GameObject attackerObject, RecoilType recoilType)
    {
        if (IsServer || IsOwner)
        {
            ulong attackerId = attackerObject?.GetComponent<NetworkObject>()?.NetworkObjectId ?? 0;
            TakeDamageServerRpc(damage, isCrit, attackerId, recoilType);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void TakeDamageServerRpc(int damage, bool isCrit, ulong attackerId, RecoilType recoilType)
    {
        if (heroStats == null) return;
        int damageAfterDefense = DamageAfterDefense(damage);
        currentHealth.Value -= damageAfterDefense;
        if (currentHealth.Value < 0) currentHealth.Value = 0;

        if (objectPool != null)
            objectPool.GetParticleFromPool(ParticleType.EnemyStrike1, transform.position);

        UpdateHealthBarClientRpc(currentHealth.Value, maxHealth.Value);

        if (currentHealth.Value <= 0)
            DieServerRpc();
    }

    [ClientRpc]
    private void UpdateHealthBarClientRpc(int current, int max)
    {
        if (IsOwner)
        {
            HeroHealthUpdated?.Invoke(current);
            healthTextSTR = current + "/" + max;
            if (currentHealthText != null)
                currentHealthText.text = healthTextSTR;
            if (healthBar != null)
                healthBar.UpdateBarValues(current, max);
        }
    }

    int DamageAfterDefense(int dmg)
    {
        if (heroStats != null)
        {
            float defenseScore = heroStats.GetAttribute(CharacterData.AttributeType.Defense);
            float damageReduction = 0.9f * (defenseScore / (defenseScore + 250));
            int damage = (int)(dmg * (1 - damageReduction));
            return damage > 0 ? damage : 1;
        }
        return dmg;
    }

    public int GetMaxHealth()
    {
        return maxHealth.Value;
    }

    [ServerRpc(RequireOwnership = true)]
    private void DieServerRpc()
    {
        Debug.Log("HERO IS DEAD");
        anim.SetBool("die", true);
    }

    public void UpdateHealthStats()
    {
        if (IsOwner)
            UpdateHealthStatsServerRpc();
    }

    [ServerRpc(RequireOwnership = true)]
    private void UpdateHealthStatsServerRpc()
    {
        int previousMaxHealth = maxHealth.Value;
        if (heroStats != null)
            maxHealth.Value = heroStats.GetAttribute(CharacterData.AttributeType.Health) * 10;
        currentHealth.Value += maxHealth.Value - previousMaxHealth;
        if (currentHealth.Value > maxHealth.Value) currentHealth.Value = maxHealth.Value;

        UpdateHealthBarClientRpc(currentHealth.Value, maxHealth.Value);
    }

    public void RecoverHealth(int flatAmount)
    {
        if (IsOwner)
            RecoverHealthServerRpc(flatAmount);
    }

    public void RecoverHealth(float percentage)
    {
        if (IsOwner)
            RecoverHealthPercentageServerRpc(percentage);
    }

    [ServerRpc(RequireOwnership = true)]
    private void RecoverHealthServerRpc(int flatAmount)
    {
        currentHealth.Value += flatAmount;
        if (currentHealth.Value > maxHealth.Value) currentHealth.Value = maxHealth.Value;

        UpdateHealthBarClientRpc(currentHealth.Value, maxHealth.Value);
    }

    [ServerRpc(RequireOwnership = true)]
    private void RecoverHealthPercentageServerRpc(float percentage)
    {
        currentHealth.Value = (int)(currentHealth.Value + (maxHealth.Value * percentage));
        if (currentHealth.Value > maxHealth.Value) currentHealth.Value = maxHealth.Value;

        UpdateHealthBarClientRpc(currentHealth.Value, maxHealth.Value);
    }

    public void AssignHealthBar(HeroHealthBar bar)
    {
        if (IsOwner)
        {
            healthBar = bar;
            if (healthBar != null)
                healthBar.UpdateBarValues(currentHealth.Value, maxHealth.Value);
        }
    }
}