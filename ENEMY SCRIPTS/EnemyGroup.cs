using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

//Functions as a cycling aggro circle around the hero whose client owns it
public static class EnemyGroup
{
    public static List<GameObject> Enemies = new List<GameObject>();
    public static readonly int maxAttackers = 20;
    private static Transform heroPos;
    public static readonly float aggroRadius = 12f;

    public static void RegisterHeroInitialize(Transform Hero)
    {
        heroPos = Hero;
    }

    public static void CycleAggroSphere()
    {
        //Enemies.ForEach(e =>
        //{
        //    if (e.GetComponent<EnemyController>().GetState() != EnemyController.EnemyState.Attack)
        //    {
        //        e.transform.localScale = Vector3.one;
        //    }
        //});
        Enemies.RemoveAll(enemy =>
        {
            var state = enemy.GetComponent<EnemyController>()?.GetState();
            if (state != EnemyController.EnemyState.Attack)
            {
               // Debug.Log($"Removing enemy: {enemy.name}, state: {state}");
                return true;
            }
            return false;
        });

        if (heroPos != null)
        {
            Collider[] cols = Physics.OverlapSphere(heroPos.position, aggroRadius);

            var closestEnemies = cols
                .Where(collider => collider.CompareTag("enemy")
                && !Enemies.Contains(collider.gameObject)
                && collider.gameObject.GetComponent<EnemyController>()?.GetState() == EnemyController.EnemyState.WaitToAttack)
                .OrderBy(collider => Vector3.Distance(heroPos.position, collider.transform.position))
                .Take(maxAttackers - Enemies.Count)
                .Select(collider => collider.gameObject)
                .ToList();

            Enemies.AddRange(closestEnemies);
            //Don't change state of all enemies, just the newly added ones
            foreach (var e in closestEnemies)
            {
                e.GetComponent<EnemyController>().OnAddedToEnemyGroup();
            }
        }
       // Debug.Log("Enemies Attacking Count: " + Enemies.Count());
        //foreach (GameObject enemy in Enemies)
        //{
        //    enemy.transform.localScale = new Vector3(1.4f, 1.4f, 1.4f);
        //}
    }

}
