using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class TreasureChest : MonoBehaviour
{
    [SerializeField]
    private bool isGoldChest;
    [SerializeField]
    private bool randomizeLoot;
    Animator animator;
    private bool isOpen;
    private bool playerIsNearby;
    EnemyDropItems dropScript;
    AudioSource sfx;
    GameObject nearbyPlayer;
    GameObject buttonIndicator;

    // Start is called before the first frame update
    void Start()
    {
        sfx = GetComponent<AudioSource>();
        isOpen = false;
        animator = GetComponent<Animator>();
        dropScript = GetComponent<EnemyDropItems>();
        buttonIndicator = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>().GetActionButton();
    }

    void Open()
    {

        if (!isGoldChest)
        {
            sfx.Play();
            animator.SetTrigger("open");
            dropScript.dropItems(nearbyPlayer, false);
        }
        else
        {
            if (HeroDataManager.keys > 0)
            {
                sfx.Play();
                animator.SetTrigger("open");
                dropScript.dropItems(nearbyPlayer, false);
            }
        }
        buttonIndicator.SetActive(false);
        isOpen = true;
        HeroDataManager.keys--;
    }

    void Update()
    {
        if (playerIsNearby && !isOpen && HeroDataManager.keys > 0)
        {
            buttonIndicator.SetActive(true);
            Debug.Log("And has a key");
            if (Input.GetKeyDown(KeyCode.E))
            {
                Open();
                Debug.Log("Opening Chest");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isOpen)
        {
            if (other.CompareTag("Player"))
            {
                buttonIndicator.SetActive(true);
                playerIsNearby = true;
                nearbyPlayer = other.gameObject;
                Debug.Log("Player is nearby");
            }
        }

    }
    private void OnTriggerExit(Collider other)
    {
        if (!isOpen)
        {
            if (other.CompareTag("Player"))
            {
                buttonIndicator.SetActive(false);
                playerIsNearby = false;
                nearbyPlayer = null;
            }
        }

    }
}
