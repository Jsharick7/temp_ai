using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stomp1 : ITickable, ExecutionBehavior, IClickWorldSpace
{
    public event Action<ExecutionBehavior> AwaitUserCircle;
    public event Action<ExecutionBehavior> LocationWasClicked;
    public event Action<ExecutionBehavior> ExecutionWasCompleted;

    private GameObject groundImpactParticles;
    private GameObject playerCaster;


    float leapTime = 0.5f;
    float arcHeight = 3.5f;
    Vector3 leapTargetPosition;
    Vector3 startPosition;
    bool isLeaping = false;
    float elapsedTime = 0f;
    public Stomp1()
    {
        TickManager.Instance.registerTickable(this);
    }

    public void Tick(float deltaTime)
    {
        if (!isLeaping) { return; }

        elapsedTime += deltaTime;

        if (playerCaster != null)
        {
            // Vector3 startPosition = playerCaster.transform.position;

            float progress = Mathf.Clamp01(elapsedTime / leapTime);

            Vector3 currentPosition = Vector3.Lerp(startPosition, leapTargetPosition, progress);
            currentPosition.y += Mathf.Sin(progress * Mathf.PI) * arcHeight;
            playerCaster.transform.position = currentPosition;
            if (elapsedTime > leapTime)
            {
                isLeaping = false;
                elapsedTime = 0f;
                playerCaster.transform.position = leapTargetPosition;
                onFinishLeap();
            }
        }
        else
        {
            Debug.LogError("Stomp1: PlayerCaster is NULL!");
        }
    }


void onFinishLeap()
    {
        PlayParticles();
        DoAoeDamage();
        ExecutionWasCompleted?.Invoke(this);
    }
    public void ClickedExecution(Vector3 positionClicked)
    {
        LocationWasClicked?.Invoke(this);
        startPosition = playerCaster.transform.position;
        leapTargetPosition = positionClicked;
        playerCaster.transform.LookAt(leapTargetPosition);
        isLeaping = true;

    }

    void DoAoeDamage()
    {
        //these recycled implementations should be in a utility or common classes somehow..
    }

    void PlayParticles()
    {
        if (groundImpactParticles != null)
        {
            GameObject particleInstance = GameObject.Instantiate(groundImpactParticles, leapTargetPosition, Quaternion.identity);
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
    }
    public void Execute(GameObject caster)
    {
        Debug.Log("Stomp 1 execute");
        playerCaster = caster;
        AwaitUserCircle?.Invoke(this);
    }

    public void Initialize(AbilityData abilityData)
    {
        groundImpactParticles = abilityData.castGroundParticles;
    }


}
