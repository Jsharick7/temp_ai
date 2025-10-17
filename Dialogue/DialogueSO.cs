
using UnityEngine;
using System;

[Serializable]
public struct DialogueKey
{
    public WorldName world;    // "Japan"
    public LevelName level;    // "Tokyo"
    public DialogueTextID dialogueID; // "Garrick1" -- this is just a reference to the data point -- not the text or audio itself!

    public DialogueKey(WorldName world, LevelName level, DialogueTextID id)
    {
        this.world = world;
        this.level = level;
        this.dialogueID = id;
    }

    public override string ToString() => $"{world}/{level}/{dialogueID}";
}

[CreateAssetMenu(fileName = "DialogueSO", menuName = "ScriptableObjects/DialogueSO", order = 1)]
public class DialogueSO : ScriptableObject
{
    public DialogueKey key;         
    public Sprite heroHead;         
    public string nameText;         
    public string dialogueText;         
    public AudioClip dialogueVoice; 
}

#region WorldNames
// Enums
public enum WorldName {
    America,
    Japan
}
#endregion

#region LevelNames
//all levels can go in here if they have unique names. even if they dont,
//they still can because they belong to the parent world in the hierarchy
public enum LevelName { 
    Appalachia,
    DisneyWorld,
    Tokyo
}
#endregion

#region DialogueTextIDs
//Name these whatever way makes sense to you. maybe scene order, or character name and the gist of what they say, whatever.
public enum DialogueTextID {
    Garrick1,
    Jeff_GTFO_of_here
}
#endregion
