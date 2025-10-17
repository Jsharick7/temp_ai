using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ItemBounce : MonoBehaviour
{
    private Rigidbody rb;
    private float bounceHeight;
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private List<AudioClip> coinChimes;
    [SerializeField]
    private AudioClip coin01;
    [SerializeField]
    private AudioClip coin02;
    [SerializeField]
    private AudioClip coin03;
    [SerializeField] 
    private AudioClip coin04;
    [SerializeField]
    private AudioClip spiritChime;
    bool isCoin;
    
    void Awake()
    {
        if(GetComponent<Rigidbody>())
        rb = GetComponent<Rigidbody>();

        if(GetComponent<AudioSource>()) 
        audioSource = GetComponent<AudioSource>();
        coinChimes = new List<AudioClip>();
        coinChimes.Add(coin01);
        coinChimes.Add(coin02);
        coinChimes.Add(coin03);
        coinChimes.Add(coin04);
    }
    private void OnEnable()
    {
        bounceHeight = 7f;
    }
    // Optional if you want to add additional behavior when the object hits something
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("ground"))
        {
            // Optional: Apply a custom force to make it bounce even more
            Vector3 bounceForce = Vector3.up * bounceHeight;  // Adjust force as needed
            rb.AddForce(bounceForce, ForceMode.Impulse);
            audioSource.Play();
            bounceHeight = bounceHeight / 2;
            if(bounceHeight < .3f) { bounceHeight = 0; }
        }
    }

    public void checkIfCoin(bool checkCoin) 
    {
        isCoin = checkCoin;
        if (isCoin)
        {
            int coinTone = Random.Range(0, coinChimes.Count);
            audioSource.clip = coinChimes[coinTone];
            audioSource.Play();

        }
        else
        {
            audioSource.clip = spiritChime;
            audioSource.Play();
        }
    }
}
