using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class EnemyItemDrop : MonoBehaviour, iCollectible
{
    private PoolManager objectPool;
    Transform[] items;
    int[] itemValue;
    int spiritShard = 0;
    int gold = 0;
    int trophy = 0;
    int trophyType = 0;
    private GameObject playerToGive;
    private GameObject killingPlayer;
    private Transform droppingEnemy;
    Rigidbody rb;
    //float launchAngle = 80f; // The angle in degrees for the arch trajectory
    private bool goToPlayer = false;
    float timeFromAwake = 0;
    public float launchForce = 1000f;              // Strength of the launch
    public float coneAngle = 90f;                // Angle of the cone in degrees
    public Vector3 launchDirection = Vector3.up; // Default launch direction is upwards
    private ItemBounce bounceScript;
    public GameObject pickupParticle;
    [SerializeField] private Material bronzeCoin;
    [SerializeField] private Material silverCoin;
    [SerializeField] private Material goldCoin;
    private CollectibleType type;
    private int qty;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (timeFromAwake > 0)
        {
            timeFromAwake -= Time.deltaTime;
        }
        else
        {
            goToPlayer = true;
        }
        if (goToPlayer)
        {
            transform.DOMove(killingPlayer.transform.position + new Vector3 (0, 1, 0), .5f);
        }

    }

    void Start()
    {
        bounceScript = GetComponent<ItemBounce>();
        objectPool = GameObject.FindGameObjectWithTag("PoolManager").GetComponent<PoolManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Check if the item is collected by the player
        {
            playerToGive = other.gameObject;
            Collect(playerToGive);
        }
    }

    void Collect(GameObject playerToGive)
    {
        playerToGive.GetComponent<HeroControllerManager>().ReceiveCollectible(type, qty);
        objectPool.ReturnCollectible(gameObject);
        if(pickupParticle != null)
        {
            Instantiate(pickupParticle, transform.position, Quaternion.identity);
        }

    }

    public void SetValues(int ss, int g, int t, int tt, GameObject player, Transform enemyPosition)
    {
        if(bounceScript)
        {
            bounceScript.checkIfCoin(checkIfCoin(g, ss));
        }

        else
        {
            bounceScript = GetComponent<ItemBounce>();
            bounceScript.checkIfCoin(checkIfCoin(g, ss));
        }
        spiritShard = ss;
        gold = g;
        trophy = t;
        trophyType = tt;

        timeFromAwake = 4f;
        goToPlayer = false;
        killingPlayer = player;
        droppingEnemy = enemyPosition;
        items = new Transform[transform.childCount];
        itemValue = new int[4];
        for (int i = 0; i < transform.childCount; i++)
        {
            items[i] = transform.GetChild(i);

        }
        for (int j = items.Length - 1; j > -1; j--)
        {
            if (itemValue[j] > 0)
            {
                items[j].gameObject.SetActive(true);
            }
            else { items[j].gameObject.SetActive(false); }

        }

        if (ss > 0)
        {

            items[0].gameObject.SetActive(true);
            type = CollectibleType.SpiritShard;
            qty = ss;

        }
        else if (g > 0)
        {

            items[1].gameObject.SetActive(true);
            if (g < 10)
            {
                items[1].GetComponent<Renderer>().material = bronzeCoin;
            }
            else if (g > 9 && g < 50)
            {
                items[1].GetComponent<Renderer>().material = silverCoin;
            }
            else
            {
                items[1].GetComponent<Renderer>().material = goldCoin;
            }
            type = CollectibleType.Gold;
            qty = g;
        }
        else if (t > 0)
        {
            items[2].GetChild(tt).gameObject.SetActive(true);
        }
        LaunchProjectile();
    }

    void LaunchProjectile()
    {
        if (rb != null)
        {
            Vector3 directionAwayFromPlayer = (transform.position - killingPlayer.transform.position).normalized;

            // Add randomness for spread effect
            Vector3 randomOffset = new Vector3(
                Random.Range(-100f, 100f),
                Random.Range(100, 500),  // Slight upward push
                Random.Range(50f, 50f)
            );

            Vector3 launchDirection = (directionAwayFromPlayer + randomOffset).normalized;

            //Vector3 randomizedDirection = GetRandomDirectionInCone(launchDirection, coneAngle); // + directionToEnemy.normalized;

            // Apply force to the Rigidbody in the randomized direction
            rb.AddForce(launchDirection * launchForce * 2, ForceMode.Impulse);
        }
        else
        {
            Debug.LogError("Rigidbody component missing on the projectile prefab.");
        }
    }

    Vector3 GetRandomDirectionInCone(Vector3 direction, float angle)
    {
        // Generate a random rotation within the specified cone angle
        Quaternion randomRotation = Quaternion.Euler(
        Random.Range(-angle / 2f, angle / 2f),
        Random.Range(-angle / 2f, angle / 2f),
        0f);

    // Apply the random rotation to the specified direction
    Vector3 randomizedDirection = randomRotation * direction.normalized;
    return randomizedDirection.normalized;
    }
    bool checkIfCoin(int coin, int spiritShard)
    {
        return coin > spiritShard;
    }
}
