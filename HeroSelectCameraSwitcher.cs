using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroSelectCameraSwitcher : MonoBehaviour
{
    [SerializeField]
    GameObject heroParent;
    List<Transform> heroList = new List<Transform>();
    [SerializeField]
    CinemachineVirtualCamera heroCam;
    [SerializeField]
    AudioSource swishPlayer;
    [SerializeField]
    AudioClip swishRSFX;
    [SerializeField]
    AudioClip swishLSFX;
    [SerializeField]
    AudioSource VoicePlayer;
    [SerializeField]
    AudioClip VoiceClip;
    int heroSelectIndex;
    int heroSelectMax;
    bool canMoveHero = true;
    Transform selectedHero;

    // Start is called before the first frame update
    void Start()
    {
        heroSelectIndex = 0;
        if(heroParent != null) 
            {
                foreach(Transform hero in heroParent.transform)
                {
                    heroList.Add(hero);
                }
            }
        heroSelectMax = heroList.Count -1;
        Debug.Log("There are " + heroSelectMax + " heroes to choose from");
        selectedHero = heroList[heroSelectIndex];
        MoveCamera(selectedHero);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetAxis("Horizontal") > 0 && canMoveHero)
        {
            heroSelectIndex++;
            if(heroSelectIndex > heroSelectMax)
            {
                heroSelectIndex = 0;
            }
            selectedHero = heroList[heroSelectIndex];
            canMoveHero = false;
            MoveCamera(selectedHero);
            PlaySwishSFX(swishRSFX);
        }
        if (Input.GetAxis("Horizontal") < 0 && canMoveHero) 
        {
            heroSelectIndex--;
            if (heroSelectIndex < 0)
            {
                heroSelectIndex = heroSelectMax;
            }
            selectedHero = heroList[heroSelectIndex];
            canMoveHero = false;
            MoveCamera(selectedHero);
            PlaySwishSFX(swishLSFX);
        }
        if (Input.GetAxis("Horizontal") == 0 && !canMoveHero)
        {
            canMoveHero = true ;
        }
    }

    void MoveCamera(Transform newHero)
    {
        heroCam.LookAt = newHero;
        heroCam.Follow = newHero;
    }

    void PlaySwishSFX(AudioClip swish)
    {
        if(swishPlayer != null)
        {
            swishPlayer.clip = swish;
            swishPlayer.Play(); 
        }
    }
}
