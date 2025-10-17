using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gate : MonoBehaviour
{
    Animator animator;
    bool isOpen = false;
    // Start is called before the first frame update
    void Start()
    {
        isOpen = false;
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(!isOpen)
        {
            if(other.tag == "Player")
            {
                if(HeroDataManager.keys > 0)
                {
                    HeroDataManager.keys--;
                    isOpen = true;
                    animator.SetBool("isOpen", isOpen);
                }
            }
        }
    }

}
