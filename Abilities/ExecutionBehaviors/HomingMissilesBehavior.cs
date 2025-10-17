//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//[CreateAssetMenu(fileName = "HomingMissilesBehavior", menuName = "ScriptableObjects/Execution Behaviors/HomingMissilesBehavior")]
//public class HomingMissilesBehavior : ExecutionBehavior
//{
//    public GameObject missilePrefab;  
//    public int numberOfMissiles = 10; //changeable per level data? 
//    public float missileSpeed; //levelData.speed
//    public float homingCurveStrength = 1f;
//    private float delayLaunch = 0f; //Incremental delay between missiles
//    private float delayIncrement = 0.06f;

//    public override void Execute(LevelData levelData, GameObject caster)
//    {
//        delayLaunch = 0f;
//        // Get the targets within range of the caster
//        List<GameObject> enemiesInRange = GetEnemiesInRange(caster.transform.position, levelData.range);

//        if (enemiesInRange.Count == 0)
//        {
//            Debug.Log("No enemies found within range. Spell will not cast.");
//            return; 
//        }

//        float missileDamage = levelData.damage / numberOfMissiles;

//        for (int i = 0; i < numberOfMissiles; i++)
//        {
//            delayLaunch += delayIncrement;
//            GameObject target = enemiesInRange[Random.Range(0, enemiesInRange.Count)];
//            GameObject missile = Object.Instantiate(missilePrefab, caster.transform.position, Quaternion.identity);
//            Missile missileScript = missile.AddComponent<Missile>();
//            missileScript.Initialize(missileDamage, target, missileSpeed, homingCurveStrength, delayLaunch);
//        }
//    }

//    private List<GameObject> GetEnemiesInRange(Vector3 casterPosition, float radius)
//    {
//        List<GameObject> enemiesInRange = new List<GameObject>();
//        Collider[] colliders = Physics.OverlapSphere(casterPosition, radius);

//        foreach (Collider collider in colliders)
//        {
//            if (collider.CompareTag("enemy"))  
//            {
//                enemiesInRange.Add(collider.gameObject);
//            }
//        }

//        return enemiesInRange;
//    }
//}

//public class Missile : MonoBehaviour
//{
//    private GameObject target;
//    private float damage;
//    private float speed;
//    private float curveStrength;
//    private Vector3 initialDirection;
//    private bool homingStarted = false;
//    private float delay;

//    private void Update()
//    {
//        if (target != null)
//        {
//            if (!homingStarted && transform.position.y > 40f) // Assuming after missile moves up a bit, it will start homing
//            {
//                homingStarted = true;
//                //GetComponent<Rigidbody>().velocity = Vector3.zero;
//            }

//            if (homingStarted)
//            {
//                Vector3 directionToTarget = target.transform.position - transform.position;

//                Vector3 homingDirection = Vector3.RotateTowards(transform.forward, directionToTarget, curveStrength * Time.deltaTime, 0f);
//                transform.rotation = Quaternion.LookRotation(homingDirection);

//                GetComponent<Rigidbody>().velocity = transform.forward * speed;

//                if (Vector3.Distance(transform.position, target.transform.position) <= 0.1f)
//                {
//                    Destroy(gameObject);
//                }
//            }
//        }
//        else
//        {
//            // Destroy missile if no target is assigned
//            Destroy(gameObject);
//        }
//    }

//    public void Initialize(float missileDamage, GameObject targetObject, float missileSpeed, float homingStrength, float delayLaunch)
//    {
//        damage = missileDamage;
//        target = targetObject;
//        speed = missileSpeed;
//        curveStrength = homingStrength;
//        delay = delayLaunch;

//        if (target != null)
//        {
//            StartCoroutine(DelayLaunch(delay));
//        }
//    }
//    private IEnumerator DelayLaunch(float delayTime)
//    {
//        yield return new WaitForSeconds(delayTime);
//        initialDirection = transform.up;
//        GetComponent<Rigidbody>().velocity = initialDirection * speed;
//    }


//}


