
using UnityEngine;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    // Nested dictionary: World -> Level -> Dialogue -> DialogueSO
    private Dictionary<WorldName, Dictionary<LevelName, Dictionary<DialogueTextID, DialogueSO>>> dialogueDatabase
        = new Dictionary<WorldName, Dictionary<LevelName, Dictionary<DialogueTextID, DialogueSO>>>();

    //Make all of the SO's whenever you want, but as soon as you make them, add them to this list in inspector
    [SerializeField] private List<DialogueSO> allDialogues = new List<DialogueSO>(); 

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildDialogueDatabase();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void BuildDialogueDatabase()
    {
        foreach (var dialogue in allDialogues)
        {
            WorldName world = dialogue.key.world;
            LevelName level = dialogue.key.level;
            DialogueTextID dlg = dialogue.key.dialogueID;

            // Ensure world exists
            if (!dialogueDatabase.ContainsKey(world))
                dialogueDatabase[world] = new Dictionary<LevelName, Dictionary<DialogueTextID, DialogueSO>>();

            // Ensure level exists within world
            if (!dialogueDatabase[world].ContainsKey(level))
                dialogueDatabase[world][level] = new Dictionary<DialogueTextID, DialogueSO>();

            // Add dialogue
            dialogueDatabase[world][level][dlg] = dialogue;
        }
    }

    public DialogueSO GetDialogue(DialogueKey key)
    {
        if (dialogueDatabase.TryGetValue(key.world, out var levels))
            if (levels.TryGetValue(key.level, out var dialogues))
                if (dialogues.TryGetValue(key.dialogueID, out var dialogData))
                    return dialogData;
        return null;
    }

    public List<DialogueSO> GetAllDialogues() => allDialogues; // Public getter for editor


}
