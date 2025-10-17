using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using Unity.VisualScripting;

public class CamPivot : MonoBehaviour
{
    private Transform hero;
    private HeroMove heroMove; // Reference to HeroMove to access networkPosition

    // Preserve commented-out event system
    private void OnEnable()
    {
        //HeroMove.OnHeroSpawned += SetHeroTarget;
    }

    private void OnDisable()
    {
        //HeroMove.OnHeroSpawned -= SetHeroTarget;
    }

    private void SetHeroTarget(Transform h)
    {
        hero = h;
        heroMove = h.GetComponent<HeroMove>(); // Cache HeroMove for networkPosition
    }

    // Called when the camera is spawned for the client
    private void Start()
    {
        // Find the owning player's hero (client-side)
        if (NetworkManager.Singleton.IsClient)
        {
            foreach (var playerObject in NetworkManager.Singleton.SpawnManager.SpawnedObjectsList)
            {
                if (playerObject.IsOwner && playerObject.GetComponent<HeroMove>() != null)
                {
                    SetHeroTarget(playerObject.transform);
                    break;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (hero != null && heroMove != null)
        {
            // Use the networked position from HeroMove
            transform.position = heroMove.NetworkPosition;
        }
    }
}