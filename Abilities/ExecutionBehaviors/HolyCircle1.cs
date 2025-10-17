using System;
using UnityEngine;

public class HolyCircle1 : ExecutionBehavior, IClickWorldSpace
{
    public event Action<ExecutionBehavior> AwaitUserCircle;
    public event Action<ExecutionBehavior> LocationWasClicked;
    public event Action<ExecutionBehavior> ExecutionWasCompleted;

    private GameObject particlePrefab;

    public void Initialize(AbilityData abilityData)
    {
        particlePrefab = abilityData.castGroundParticles;

    }

    public void Execute(GameObject caster)
    {
        // Logic for AOE healing
        Debug.Log("Holy Cirlce 1 executed");
        AwaitUserCircle?.Invoke(this);
    }

    public void ClickedExecution(Vector3 positionClicked)
    {
        LocationWasClicked?.Invoke(this);

        Debug.Log("Holy Cirlce 1 clicked area : " + positionClicked);
        if (particlePrefab != null)
        {
            GameObject particleInstance = GameObject.Instantiate(particlePrefab, positionClicked, Quaternion.identity);
            ParticleSystem ps = particleInstance.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Play();
                float duration = ps.main.duration + ps.main.startLifetime.constantMax;
                GameObject.Destroy(particleInstance, duration);
            }
        }
        else
        {
            Debug.LogError("Particle Prefab is not assigned!");
        }

        ExecutionWasCompleted?.Invoke(this);

    }
}
