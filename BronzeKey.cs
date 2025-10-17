using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BronzeKey : MonoBehaviour, iCollectible
{
    [SerializeField] private ParticleSystem pickupParticle;
    [SerializeField] private int qty;

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            Collect(other.gameObject);
            Destroy(this.gameObject);
        }
    }
    void Collect(GameObject playerToGive)
    {
        HeroDataManager.keys++;
        if (pickupParticle != null)
        {
            playerToGive.GetComponent<HeroControllerManager>().ReceiveCollectible(CollectibleType.Key, qty);
            Instantiate(pickupParticle, transform.position, Quaternion.identity);
        }
    }
}
