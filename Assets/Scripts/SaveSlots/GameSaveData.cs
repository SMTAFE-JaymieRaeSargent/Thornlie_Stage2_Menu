using UnityEngine;

[System.Serializable]
public class GameSaveData 
{
    public string characterName;
    public int level;
    public int experience;
    public float currentHealth;
    public int maxHealth;
    public Vector3 playerPosition;
    public Vector3 playerRotation;
    public string systemTimeDate;
}

