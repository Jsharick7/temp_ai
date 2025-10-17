using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class HeroCameraManager : MonoBehaviour
{
    private VirtualCameraManager vcManager;
    private Transform VcFreeTransform;
    private CinemachineVirtualCamera vcam;
    private CinemachineBasicMultiChannelPerlin noise;
    private CinemachineTransposer followOffset;
    private CinemachineComposer trackedObjectOffset;
    private HeroMove heroMove; // Reference to networked HeroMove
    int enemiesOnScreenWeight = 0;
    float timerReset = 3;
    float timer = 3;

    private int smallEnemyWeight = 10;
    private int mediumEnemyWeight = 30;
    private int bigEnemyWeight = 100;

    private float noFocalLength = 50;
    private float smallFocalLength = 40;
    private float mediumFocalLength = 35;
    private float bigFocalLength = 30;

    private Vector3 noFollowOffset = new Vector3(0f, 4.5f, -13f);
    private Vector3 smallFollowOffset = new Vector3(0f, 4.5f, -14f);
    private Vector3 mediumFollowOffset = new Vector3(0f, 5.75f, -14.5f);
    private Vector3 bigFollowOffset = new Vector3(0f, 10f, -13f);

    private Vector3 noTrackOffset = new Vector3(0f, 2f, 0f);
    private Vector3 smallTrackOffset = new Vector3(0f, 2.5f, 0f);
    private Vector3 mediumTrackOffset = new Vector3(0f, 2.5f, 0f);
    private Vector3 bigTrackOffset = new Vector3(0f, 3f, 0f);

    void Start()
    {
        vcManager = Camera.main.transform.GetComponentInChildren<VirtualCameraManager>();
        if (vcManager != null)
        {
            VcFreeTransform = vcManager.GetVcFreeTransform();
            vcam = VcFreeTransform.GetComponent<CinemachineVirtualCamera>();
            followOffset = vcam.GetCinemachineComponent<CinemachineTransposer>();
            trackedObjectOffset = vcam.GetCinemachineComponent<CinemachineComposer>();
            noise = vcam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        }
        heroMove = GetComponentInParent<HeroMove>(); // Assume attached to hero or camera child
        if (heroMove == null)
        {
            Debug.LogWarning("HeroMove not found in parent hierarchy.");
        }
    }

    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        else
        {
            CheckEnemiesInRange();
            timer = timerReset;
        }
    }

    void CheckEnemiesInRange()
    {
        if (heroMove == null) return;

        int currentWeight = 0;
        Vector3 heroPosition = heroMove.NetworkPosition; // Use networked position
        Collider[] potentialTargets = Physics.OverlapSphere(heroPosition, 30);
        foreach (Collider target in potentialTargets)
        {
            if (target.CompareTag("enemy"))
            {
                Vector3 direction = target.transform.position - heroPosition;
                if (!Physics.Raycast(heroPosition, direction.normalized, 30, 8))
                {
                    if (target.GetComponent<NetworkObject>() != null && target.GetComponent<EnemyController>() != null)
                    {
                        currentWeight += target.GetComponent<EnemyController>().GetEnemyWeight();
                    }
                }
            }
        }

        if (currentWeight > bigEnemyWeight)
        {
            StartCoroutine(LerpCamFocus(bigFocalLength, bigFollowOffset, bigTrackOffset));
        }
        else if (currentWeight > mediumEnemyWeight)
        {
            StartCoroutine(LerpCamFocus(mediumFocalLength, mediumFollowOffset, mediumTrackOffset));
        }
        else if (currentWeight > smallEnemyWeight)
        {
            StartCoroutine(LerpCamFocus(smallFocalLength, smallFollowOffset, smallTrackOffset));
        }
        else
        {
            StartCoroutine(LerpCamFocus(noFocalLength, noFollowOffset, noTrackOffset));
        }
    }

    IEnumerator LerpCamFocus(float focalLength, Vector3 targetFollowOffset, Vector3 targetTrackedOffset)
    {
        float elapsed = 0f;
        float duration = 1;
        float startFOV = vcam.m_Lens.FieldOfView;
        float targetFOV = FOVToFocalLength(focalLength);
        Vector3 startFollowOffset = followOffset != null ? followOffset.m_FollowOffset : Vector3.zero;
        Vector3 startTrackedOffset = trackedObjectOffset != null ? trackedObjectOffset.m_TrackedObjectOffset : Vector3.zero;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            vcam.m_Lens.FieldOfView = Mathf.Lerp(startFOV, targetFOV, t);

            if (followOffset != null)
                followOffset.m_FollowOffset = Vector3.Lerp(startFollowOffset, targetFollowOffset, t);

            if (trackedObjectOffset != null)
                trackedObjectOffset.m_TrackedObjectOffset = Vector3.Lerp(startTrackedOffset, targetTrackedOffset, t);

            yield return null;
        }

        // Ensure final values are exact
        vcam.m_Lens.FieldOfView = targetFOV;
        if (followOffset != null)
            followOffset.m_FollowOffset = targetFollowOffset;
        if (trackedObjectOffset != null)
            trackedObjectOffset.m_TrackedObjectOffset = targetTrackedOffset;
    }

    float FOVToFocalLength(float fovDegrees, float sensorSize = 24f)
    {
        return sensorSize / (2f * Mathf.Tan(0.5f * fovDegrees * Mathf.Deg2Rad));
    }

    public void ShakeOnHit(float intensity, float duration)
    {
        StartCoroutine(DoShake(intensity, duration));
    }

    private IEnumerator DoShake(float intensity, float duration)
    {
        if (noise != null)
        {
            noise.m_AmplitudeGain = intensity;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                noise.m_AmplitudeGain = Mathf.Lerp(intensity, 0f, elapsed / duration);
                yield return null;
            }

            noise.m_AmplitudeGain = 0f;
        }
    }
}