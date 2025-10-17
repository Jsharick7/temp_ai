using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyDropItems : MonoBehaviour
{
    int[] itemDrops = null; 
    private PoolManager objectPool;
    private GameObject killingPlayer;
    // Start is called before the first frame update
    void Start()
    {
        objectPool = FindObjectOfType<PoolManager>();
        if (objectPool == null)
        {
            Debug.LogError("ObjectPool not found in the scene.");
        }
    }
    private void Update()
    {

    }

    public void dropItems(GameObject player, bool isEnemy = true)
    {
        if(isEnemy)
        {
            killingPlayer = player;
            itemDrops = new int[6];
            setDropTypes();
            distributeDrops(itemDrops[0], itemDrops[1], itemDrops[2], itemDrops[3], itemDrops[4], itemDrops[5]);
        }
        else
        {
            Debug.Log("Opened Treasure Chest");
            killingPlayer = player;
            itemDrops = new int[6];
            calculateGoldGiven(2000);
            StartCoroutine(DistributeGold(itemDrops[0], itemDrops[1], itemDrops[2]));
        } 
    }

    void distributeDrops(int coin1, int coin10, int coin50, int shard, int trophy, int trophyType)
    {
        Vector3 dropPosition = this.transform.position;
        int totalDrops = coin1 + coin10 + coin50 + shard + trophy;
        GameObject[] currentItem = new GameObject[totalDrops];
        for (int drops = 0; drops < totalDrops; drops++)
        {
            for (int coin1s = coin1;  coin1s > 0; coin1s --)
            {
                currentItem[drops] = objectPool.GetCollectible(dropPosition); //Debug.Log("Got 1 coin1");
                currentItem[drops].GetComponent<EnemyItemDrop>().SetValues(0, 1, 0, 0, killingPlayer, transform);
                drops++;
            }
            for (int coin10s = coin10; coin10s > 0; coin10s --)
            {
                currentItem[drops] = objectPool.GetCollectible(dropPosition); //Debug.Log("Got 1 coin10");
                currentItem[drops].GetComponent<EnemyItemDrop>().SetValues(0, 10, 0, 0, killingPlayer, transform);
                drops++;
            }
            for (int coin50s = coin50; coin50s > 0; coin50s --)
            {
                currentItem[drops] = objectPool.GetCollectible(dropPosition); //Debug.Log("Got 1 coin50");
                currentItem[drops].GetComponent<EnemyItemDrop>().SetValues(0, 50, 0, 0, killingPlayer, transform);
                drops++;
            }
            for (int shards = shard; shards > 0; shards --)
            {
                currentItem[drops] = objectPool.GetCollectible(dropPosition); //Debug.Log("Got 1 spirit shard");
                currentItem[drops].GetComponent<EnemyItemDrop>().SetValues(1, 0, 0, 0, killingPlayer, transform);
                drops++;
            }
            for (int trophies = trophy; trophies > 0; trophies --)
            {
                currentItem[drops] = objectPool.GetCollectible(dropPosition); //Debug.Log("Got 1 Trophy");
                currentItem[drops].GetComponent<EnemyItemDrop>().SetValues(0, 0, 1, trophyType, killingPlayer, transform);
                drops++;
            }
        }
    }
    IEnumerator DistributeGold(int coin1, int coin10, int coin50)
    {
        Vector3 dropPosition = this.transform.position;
        int totalDrops = coin1 + coin10 + coin50;
        GameObject[] currentItem = new GameObject[totalDrops];
        for (int drops = 0; drops < totalDrops; drops++)
        {
            for (int coin1s = coin1; coin1s > 0; coin1s--)
            {
                currentItem[drops] = objectPool.GetCollectible(dropPosition); //Debug.Log("Got 1 coin1");
                currentItem[drops].GetComponent<EnemyItemDrop>().SetValues(0, 1, 0, 0, killingPlayer, transform);
                drops++;
                yield return new WaitForSeconds(0.05f);
            }
            for (int coin10s = coin10; coin10s > 0; coin10s--)
            {
                currentItem[drops] = objectPool.GetCollectible(dropPosition); //Debug.Log("Got 1 coin10");
                currentItem[drops].GetComponent<EnemyItemDrop>().SetValues(0, 10, 0, 0, killingPlayer, transform);
                drops++;
                yield return new WaitForSeconds(0.05f);
            }
            for (int coin50s = coin50; coin50s > 0; coin50s--)
            {
                currentItem[drops] = objectPool.GetCollectible(dropPosition); //Debug.Log("Got 1 coin50");
                currentItem[drops].GetComponent<EnemyItemDrop>().SetValues(0, 50, 0, 0, killingPlayer, transform);
                drops++;
                yield return new WaitForSeconds(0.05f);
            }
        }

    }
    void setDropTypes(int rng = 0 )
    {
        //0 = nothing , 1 = spirit shard, 2 = gold, 3 = Spirit + Gold, 4 = Spirit + Trophy
        //Drop Chances:
        //0 = 45%, 1 = 30%, 2 = 10%, 3 = 8%, 4 = 7%
        if(rng != 0) rng = UnityEngine.Random.Range(0, 101);
        switch (ItemTypeRange(rng)) 
        { 
            case 0:
                //YOU GET NOTHING, GOOD DAY SIR
                break;
            case 1:
                //Gold
                //Debug.Log("GOLDDD");
                calculateGoldGiven();
                
                break;
            case 2:
                //spiritShards
                calculateSpiritShards();
                break;
            case 3:
                //spirit shards + gold
                calculateSpiritShards();
                calculateGoldGiven();
                break;
            case 4:
                //spirit shards + trophy
                calculateSpiritShards();    
                break;
        }
    }

    int ItemTypeRange(int number)
    {
        if (number >= 0 && number <= 45)
        {
            return 0;
        }
        else if (number >= 46 && number <= 75)
        {
            return 1;
        }
        else if (number >= 76 && number <= 85)
        {
            return 2;
        }
        else if (number >= 86 && number <= 93)
        {
            return 3;
        }
        else if (number >= 94 && number <= 101)
        {
            return 4;
        }
        else
        {
            return 0; // For out of range values if needed
        }
    }

    void calculateSpiritShards()
    {
        //0 = 1, 1 = 2, 2 = 3, 3 = 5, 4 = 10
        //Drop Chance:
        //0 = 70%, 1 = 15%, 2 = 10%, 3 = 4.5%, 4 = 0.5%
        int amountRng = UnityEngine.Random.Range(0, 1001);
        switch (DropAmountCalculated(amountRng))
        {
            case -1:
                Debug.Log("ERROR: RNG was Negative?");
                break;
            case 0:
                itemDrops[3] = 1;
                break;
            case 1:
                itemDrops[3] = 2;
                break;
            case 2:
                itemDrops[3] = 3;
                break;
            case 3:
                itemDrops[3] = 5;
                break;
            case 4:
                itemDrops[3] = 10;
                break;

        }
    }
    void calculateGoldGiven(int amountRng = 0)
    {
        int goldTotal = 0;
        //0 = 1, 1 = 2, 2 = 3, 3 = 5, 4 = 10
        //Drop Chance:
        //0 = 70%, 1 = 15%, 2 = 10%, 3 = 4.5%, 4 = 0.5%
        if(amountRng == 0) amountRng = UnityEngine.Random.Range(0, 1001);
        switch (DropAmountCalculated(amountRng))
        {
            case -1:
                break;
            case 0:
                goldTotal = UnityEngine.Random.Range(1, 9);
                break;
            case 1:
                goldTotal = UnityEngine.Random.Range(10, 25);
                break;
            case 2:
                goldTotal = UnityEngine.Random.Range(26, 40);
                break;
            case 3:
                goldTotal = UnityEngine.Random.Range(45, 100);
                break;
            case 4:
                goldTotal = UnityEngine.Random.Range(100, 250);
                break;
            case 5:
                goldTotal = UnityEngine.Random.Range(1000, 2000);
                break;

        }

        divideGoldTotalToCoins(goldTotal);
    }
    void divideGoldTotalToCoins(int totalGold)
    {
        itemDrops[2] = (int)totalGold / 50;
        totalGold = totalGold%50;
        itemDrops[1] =(int)totalGold / 10;
        totalGold = totalGold%10;
        itemDrops[0] = totalGold;
        //Debug.Log("Dropping" + itemDrops[2] + "gold, " + itemDrops[1] + " silver, and " + itemDrops[0] + " copper.");

    }
    int DropAmountCalculated(int number)
    {
        if (number >= 0 && number <= 100)
        {
            return 0;
        }
        else if (number >= 101 && number <= 550)
        {
            return 1;
        }
        else if (number >= 551 && number <= 750)
        {
            return 2;
        }
        else if (number >= 751 && number <= 895)
        {
            return 3;
        }
        else if (number >= 896 && number < 1001)
        {
            return 4;
        }
        else if (number >= 1001)
        {
            return 5;
        }
        else
        {
            return -1; // For out of range values if needed
        }
    }
}
