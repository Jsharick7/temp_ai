using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DylansDialogueManager : MonoBehaviour
{
    [SerializeField] GameObject dialogueBox;
    [SerializeField] TextMeshProUGUI characterName;
    [SerializeField] Image characterIcon;
    [SerializeField] TextMeshProUGUI displayDialogue;
    [SerializeField] AudioSource dialogueAudioPlayer;
    [SerializeField] GameObject UIActionButton;
    CinemachineVirtualCamera dialogueCam;
    CinemachineTargetGroup dialogueGroup;
    float dialogueTimer;
    bool startTimer;
    bool isTalking;

    // Start is called before the first frame update
    void Start()
    {
        dialogueBox.SetActive(false);
        startTimer = false;
    }

    private void Update()
    {
        if(isTalking)
        {
            dialogueBox.SetActive(true);
            startTimer = false;
            //Time.timeScale = 0;
        }
        else { startTimer = true; }

        if(startTimer && dialogueTimer <= 3)
        {
            dialogueTimer += Time.unscaledDeltaTime;
        }
        else if (startTimer && dialogueTimer >= 3)
        {
            isTalking = false;
            dialogueBox.SetActive(false);
        }       
    }

    public void EnableDialogue (iDialogue speakingCharacter, string name, Sprite icon, string dialogue, AudioClip audio)
    {
        isTalking = true;
        dialogueAudioPlayer.clip = audio;
        dialogueAudioPlayer.Play();
        dialogueTimer = 0;
        characterName.text = name;
        characterIcon.sprite = icon;
        displayDialogue.text = "";
        dialogueBox.SetActive(true);
        StartCoroutine(DialogueTextDisplay(dialogue, speakingCharacter));
    }

    IEnumerator DialogueTextDisplay(string dialogue, iDialogue speakingCharacter)
    {        
        List<char> characters = dialogue.ToList();
        string currentText = string.Empty;
        foreach (char character in characters)
        {
            string convert = character.ToString();
            currentText = currentText + convert;
            displayDialogue.text = currentText;
            yield return new WaitForSeconds(.05f);
        }
        yield return new WaitForSeconds(3f);
        isTalking = false;
        speakingCharacter.StopSpeaking();
    }

    public GameObject GetActionButton()
    {
        return UIActionButton;
    }    


}
