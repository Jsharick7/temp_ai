using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trap : MonoBehaviour
{
    [SerializeField]
    private float interval = 5f;
    [SerializeField]
    private GameObject TrapDmgBox;
    [SerializeField]
    private int damage = 10;
    private float attackTime = 3;
    private bool isAttacking = false;
    private float timer = 0;
    AudioSource sfx;

    private void Awake()
    {
        sfx = GetComponent<AudioSource>();
        if (TrapDmgBox.GetComponent<TrapDamage>() == null)
        {
            TrapDmgBox.AddComponent<TrapDamage>();
            TrapDmgBox.GetComponent<TrapDamage>().damage = damage;
        }
        else
        {
            TrapDmgBox.GetComponent<TrapDamage>().damage = damage;
        }
        TrapDmgBox.SetActive(false);    
        isAttacking = false;

    }
    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(!isAttacking)
        {
            if(timer > interval)
            {
                TrapDmgBox.SetActive(true);
                timer = 0;
                isAttacking = true;
                sfx.Play();
            }
        }
        else if(isAttacking) 
        {
            if(timer > attackTime)
            {
                TrapDmgBox.SetActive(false);
                timer = 0;
                isAttacking = false;
            }
        }
    }
}
