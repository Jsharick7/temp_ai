using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCHasDialogue : MonoBehaviour, iDialogue
{
    [SerializeField] GameObject speechBubble;
    [SerializeField] string characterName;
    [SerializeField] Sprite characterIcon;
    [SerializeField] string dialogue;
    [SerializeField] AudioClip dialogueAudio;

    DylansDialogueManager dialogueManager;
    GameObject buttonIndicator;
    Animator anim;
    bool playerIsNearby;
    bool NPCHasSpoken;
    GameObject nearbyPlayer;

    CinemachineVirtualCamera dialogueCam;
    CinemachineTargetGroup dialogueGroup;

    // Start is called before the first frame update
    void Start()
    {
        NPCHasSpoken = false;
        dialogueManager = GameObject.FindGameObjectWithTag("PoolManager").GetComponent<DylansDialogueManager>();
        buttonIndicator = dialogueManager.GetActionButton();
        anim = GetComponent<Animator>();
        GameObject[] VCDialogue;
        VCDialogue = GameObject.FindGameObjectsWithTag("VCDialogue");

        dialogueCam = VCDialogue[0].GetComponent<CinemachineVirtualCamera>();
        if(dialogueCam == null )
        {
            dialogueCam = VCDialogue[1].GetComponent<CinemachineVirtualCamera>();
            dialogueGroup = VCDialogue[0].GetComponent<CinemachineTargetGroup>();
        }
        else
        {
            dialogueGroup = VCDialogue[1].GetComponent<CinemachineTargetGroup>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(playerIsNearby && !NPCHasSpoken)
        {
            buttonIndicator.SetActive(true);
            if(Input.GetKeyDown(KeyCode.E))
            {
                Speak();
            }
        }
        speechBubble.SetActive(!NPCHasSpoken);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!NPCHasSpoken)
        {
            if (other.CompareTag("Player"))
            {
                buttonIndicator.SetActive(true);
                playerIsNearby = true;
                nearbyPlayer = other.gameObject;
            }
        }

    }
    private void OnTriggerExit(Collider other)
    {
        if (!NPCHasSpoken)
        {
            if (other.CompareTag("Player"))
            {
                buttonIndicator.SetActive(false);
                playerIsNearby = false;
                nearbyPlayer = null;
            }
        }

    }

    void Speak()
    {
        dialogueManager.EnableDialogue(this, characterName, characterIcon, dialogue, dialogueAudio);
        if(dialogueCam != null)
        {
            LoadCamTargetGroup(nearbyPlayer, this.gameObject);
            dialogueCam.Priority = 20;
        }
        NPCHasSpoken = true;
        buttonIndicator.SetActive(false);
        if(anim != null)
        {
            anim.SetBool("isTalking", true);
        }
        if(nearbyPlayer.GetComponent<HeroControllerManager>() != null)
        {
            nearbyPlayer.GetComponent<HeroControllerManager>().FreezeHero(true);
        }
    }

    public void StopSpeaking()
    {
        if(anim != null)
        {
            anim.SetBool("isTalking", false);
        }
        if (nearbyPlayer.GetComponent<HeroControllerManager>() != null)
        {
            nearbyPlayer.GetComponent<HeroControllerManager>().FreezeHero(false);
        }
        if(dialogueCam != null)
        {
            dialogueCam.Priority = 0;
        }
    }

    private void LoadCamTargetGroup(GameObject player, GameObject NPC)
    {
        var newTargets = new CinemachineTargetGroup.Target[2];

        newTargets[0] = new CinemachineTargetGroup.Target
        {
            target = player.transform,
            weight = 1f,
            radius = 0f
        };

        newTargets[1] = new CinemachineTargetGroup.Target
        {
            target = NPC.transform,
            weight = 2f,
            radius = 0f
        };

        // Set the group's targets (automatically clears old ones)
        dialogueGroup.m_Targets = newTargets;
    }
}
