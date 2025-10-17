using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour, iCollectible
{
    [SerializeField]
    CollectibleType type;
    [SerializeField]
    int qty;

    [SerializeField]
    private GameObject pickupParticle;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) 
        {
            GameObject playerToGive = other.gameObject;
            Collect(playerToGive);
        }
    }

    void Collect(GameObject playerToGive)
    {
        playerToGive.GetComponent<HeroControllerManager>().ReceiveCollectible(type, qty);
        if (pickupParticle != null)
        {
            Instantiate(pickupParticle, transform.position, Quaternion.identity);
        }
        Destroy(this.gameObject);
    }
}
