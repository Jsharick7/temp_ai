using UnityEngine;
using UnityEngine.UI;

public class Dialogue
{
    public Image heroHead;       // Character portrait
    public string nameText;      // Character name
    public string dialogue;      // Dialogue text
    public AudioClip dialogueVoice; // Voice-over

    public Dialogue(Image heroHead, string nameText, string dialogue, AudioClip dialogueVoice)
    {
        this.heroHead = heroHead;
        this.nameText = nameText;
        this.dialogue = dialogue;
        this.dialogueVoice = dialogueVoice;
    }
}
