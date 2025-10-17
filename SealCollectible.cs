using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SealCollectible : MonoBehaviour, iCollectible
{
    [SerializeField] private ParticleSystem pickupParticle;
    private GameObject playerToGive;


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Check if the item is collected by the player
        {
            playerToGive = other.gameObject;
            Collect(playerToGive);
            Destroy(this.gameObject);
        }
    }

    void Collect(GameObject playerToGive)
    {
        playerToGive.GetComponent<HeroControllerManager>().ReceiveCollectible(CollectibleType.Seal, 1);
        if (pickupParticle != null)
        {
            Instantiate(pickupParticle, transform.position, Quaternion.identity);
        }
    }
}
