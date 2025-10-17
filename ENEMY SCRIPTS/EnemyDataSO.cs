using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "ScriptableObjects/EnemyData")]
public class EnemyDataSO : ScriptableObject
{
   //public GameObject prefab;
    public int portalLevel;
    public int damage;
    public float walkSpeed;
    public float runSpeed;
    public float turnSpeed;
    public bool isRanged;
    public float potentialAttackerRange;
    public float meleeAttackRange;
    public float meleeAngle;
    public float circleExitRadius;
    public float circleHoldRadius;
    public float recoilForce;
    public float sightRange;
}
