using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class Utilities : MonoBehaviour
{
    [SerializeField] private ParticleSystem debugPS;
    private EnemyDropItems drops;
    private UIManager uiMan;
    private int counter = 0;
    // Start is called before the first frame update
    void Start()
    {
        drops = GetComponentInChildren<EnemyDropItems>();
        uiMan = FindObjectOfType<UIManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DrawDebugParticle(Vector3 position, float angle, Vector3 forward, float range)
    {
        ParticleSystem newPS = Instantiate(debugPS, position, Quaternion.LookRotation(forward));
        var shape = newPS.shape;
        shape.angle = angle / 2;
        shape.length = range;
        newPS.Play();
        Destroy(newPS.gameObject, newPS.main.startLifetime.constant);
    }

    public void SpawnDrops(GameObject obj)
    {
        drops.dropItems(obj);
    }
    public void DisplayRandomItemBanner()
    {
        CollectibleType coll = CollectibleType.None;
        switch (counter)
        {
            case 0:
                coll = CollectibleType.Gold;
                break;
            case 1:
                coll = CollectibleType.SpiritShard;
                break;
            case 2:
                coll = CollectibleType.Seal;
                break;
            case 3:
                coll = CollectibleType.Key;
                break;
            case 4:
                coll = CollectibleType.Crystal;
                break;
        }
        counter++;
        if (counter == 5) { counter = 0; }
        uiMan.DisplayItem(coll, 5);
    }
}
