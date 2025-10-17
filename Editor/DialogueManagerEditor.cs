using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[CustomEditor(typeof(DialogueManager))]
public class DialogueManagerEditor : Editor
{
    private Dictionary<WorldName, bool> worldFoldouts = new Dictionary<WorldName, bool>();
    private Dictionary<LevelName, bool> levelFoldouts = new Dictionary<LevelName, bool>();
    private DialogueSO newDialogueToAdd;

    public override void OnInspectorGUI()
    {
        DialogueManager manager = (DialogueManager)target;

        DrawPropertiesExcluding(serializedObject, "allDialogues");

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("All Dialogues", EditorStyles.boldLabel);

        // Add sorting description
        EditorGUILayout.HelpBox(
            "World foldouts are sorted by WorldName enum order. " +
            "Within each world, level foldouts are sorted by LevelName enum order. " +
            "Within each level, objects are sorted by DialogueTextID enum order. " +
            "NOTE: Duplicate SO composite keys are highlighted, so you should fix those if you don't want problems!!",
            MessageType.Info
        );

        List<DialogueSO> dialogues = manager.GetAllDialogues();
        var duplicates = FindDuplicates(dialogues);
        if (duplicates.Count > 0)
        {
            EditorGUILayout.HelpBox($"Found {duplicates.Count} duplicate keys!", MessageType.Warning);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Add New Dialogue", EditorStyles.miniBoldLabel);
        newDialogueToAdd = (DialogueSO)EditorGUILayout.ObjectField("Dialogue SO", newDialogueToAdd, typeof(DialogueSO), false);
        if (newDialogueToAdd != null && GUILayout.Button("Add Dialogue"))
        {
            if (!dialogues.Contains(newDialogueToAdd))
            {
                dialogues.Add(newDialogueToAdd);
                EditorUtility.SetDirty(manager);
            }
            else
            {
                EditorGUILayout.HelpBox("This DialogueSO is already in the list!", MessageType.Warning);
            }
            newDialogueToAdd = null;
        }

        // Sort worlds by their numeric enum value, then group
        var groupedByWorld = dialogues
            .OrderBy(d => (int)d.key.world) // Sort by WorldName numeric value
            .GroupBy(d => d.key.world);

        foreach (var worldGroup in groupedByWorld)
        {
            WorldName world = worldGroup.Key;
            if (!worldFoldouts.ContainsKey(world))
                worldFoldouts[world] = false;

            worldFoldouts[world] = EditorGUILayout.Foldout(worldFoldouts[world], $"World: {world} ({worldGroup.Count()})");

            if (worldFoldouts[world])
            {
                EditorGUI.indentLevel++;

                // Group by LevelName within this WorldName
                var groupedByLevel = worldGroup
                    .OrderBy(d => (int)d.key.level) // Sort by LevelName numeric value
                    .GroupBy(d => d.key.level);

                foreach (var levelGroup in groupedByLevel)
                {
                    LevelName level = levelGroup.Key;
                    if (!levelFoldouts.ContainsKey(level))
                        levelFoldouts[level] = false;

                    levelFoldouts[level] = EditorGUILayout.Foldout(levelFoldouts[level], $"Level: {level} ({levelGroup.Count()})");

                    if (levelFoldouts[level])
                    {
                        EditorGUI.indentLevel++;

                        // Sort dialogues within this level by DialogueTextID
                        var sortedDialogues = levelGroup
                            .OrderBy(d => (int)d.key.dialogueID) // Sort by DialogueTextID numeric value
                            .ToList();

                        for (int i = 0; i < sortedDialogues.Count; i++)
                        {
                            DialogueSO dialogue = sortedDialogues[i];
                            bool isDuplicate = duplicates.Contains(dialogue);

                            EditorGUILayout.BeginHorizontal();
                            GUI.color = isDuplicate ? Color.red : Color.white;
                            EditorGUILayout.ObjectField(dialogue, typeof(DialogueSO), false);
                            GUI.color = Color.white;

                            if (GUILayout.Button("Remove", GUILayout.Width(60)))
                            {
                                dialogues.Remove(dialogue);
                                EditorUtility.SetDirty(manager);
                                GUIUtility.ExitGUI();
                            }
                            EditorGUILayout.EndHorizontal();

                            EditorGUI.indentLevel++;
                            EditorGUILayout.LabelField($"Key: {dialogue.key.world}_{dialogue.key.level}_{dialogue.key.dialogueID}");
                            EditorGUI.indentLevel--;
                        }

                        EditorGUI.indentLevel--;
                    }
                }

                EditorGUI.indentLevel--;
            }
        }

        serializedObject.ApplyModifiedProperties();

        if (GUILayout.Button("Reset Foldouts"))
        {
            worldFoldouts.Clear();
            levelFoldouts.Clear();
        }
    }

    private List<DialogueSO> FindDuplicates(List<DialogueSO> dialogues)
    {
        var keyCount = new Dictionary<DialogueKey, int>();
        var duplicates = new List<DialogueSO>();

        foreach (var dialogue in dialogues)
        {
            DialogueKey key = dialogue.key;
            if (keyCount.ContainsKey(key))
            {
                keyCount[key]++;
                if (keyCount[key] == 2)
                    duplicates.Add(dialogues.First(d => d.key.Equals(key)));
                duplicates.Add(dialogue);
            }
            else
            {
                keyCount[key] = 1;
            }
        }
        return duplicates;
    }
}