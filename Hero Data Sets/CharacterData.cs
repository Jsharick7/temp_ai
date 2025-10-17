using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacterData", menuName = "ScriptableObjects/Character Data")]
public class CharacterData : ScriptableObject
{
    public enum StatType { Strength, Constitution, Intelligence, Agility, Luck }
    public enum AttributeType
    {
        PhysicalDamage, MagicDamage, Mana, Cooldown, Health,
        Defense, MoveSpeed, AttackSpeed, CritChance, CritMultiplier
    }

    public int[] baseStats = new int[System.Enum.GetValues(typeof(StatType)).Length];
    public int[] Str = new int[10]; //0
    public int[] Con = new int[10]; //1
    public int[] Int = new int[10]; //2
    public int[] Agi = new int[10]; //3
    public int[] Luck = new int[10]; //4

    public int[,] statToAttributeMatrix = new int[
        System.Enum.GetValues(typeof(StatType)).Length,
        System.Enum.GetValues(typeof(AttributeType)).Length];

    public void initStatMatrix()
    {
        for(int i = Str.Length - 1; i >= 0; i--)
        {
            statToAttributeMatrix[0, i] = Str[i];
        }
        for (int i = Con.Length - 1; i >= 0; i--)
        {
            statToAttributeMatrix[1, i] = Con[i];
        }
        for (int i = Int.Length - 1; i >= 0; i--)
        {
            statToAttributeMatrix[2, i] = Int[i];
        }
        for (int i = Agi.Length - 1; i >= 0; i--)
        {
            statToAttributeMatrix[3, i] = Agi[i];
        }
        for (int i = Luck.Length - 1; i >= 0; i--)
        {
            statToAttributeMatrix[4, i] = Luck[i];
        }
    }
    public int GetMatrixValue(StatType stat, AttributeType attr)
    {
        int statIndex = (int)stat;
        int attrIndex = (int)attr;
        int numAttrs = System.Enum.GetValues(typeof(AttributeType)).Length;
        return statToAttributeMatrix[statIndex,attrIndex];
    }
    
}
