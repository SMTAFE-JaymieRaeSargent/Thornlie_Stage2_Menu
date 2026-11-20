using UnityEngine;
using System.IO;
using System;
public class GameSaveAndLoad : MonoBehaviour
{
    #region Variables
    //This is the path to the name of our chosen save slot
#if UNITY_EDITOR
    string _selectedFilePath = $"{Application.dataPath}/SelectedSlot.json";
#else
    string _selectedFilePath = $"{Application.persistentDataPath}/SelectedSlot.json";
#endif
    //This is our save path
    string _filePath;
    //This is the data we want to save and load to and from the game
    public GameSaveData gameData = new GameSaveData();
    //Reference to the objects we need to save and load data from 
    public GameObject playerReference;
    #endregion

    #region Select Save Slot
    public void GetSelectedFilePath()
    {
#if UNITY_EDITOR
        _filePath = $"{Application.dataPath}/{File.ReadAllText(_selectedFilePath)}.json";
#else
        _filePath = $"{Application.persistentDataPath}/{File.ReadAllText(_selectedFilePath)}.json";
#endif
    }
    #endregion

    #region Save Game Data
    // Get the data to Save from game
    void GetDataToSave()
    {
        if (playerReference == null)
        {
            return;
        }
        gameData.characterName = playerReference.name;
        gameData.playerPosition = playerReference.transform.position;
        gameData.playerRotation = playerReference.transform.rotation.eulerAngles;
        DateTime currentDateTime = DateTime.Now;
        gameData.systemTimeDate = $"{currentDateTime}";

    }
    // Write to file
    void SaveGameDataToJson(GameSaveData data, string path)
    {
        string lineToFormatIntoJson = JsonUtility.ToJson(data);
        File.WriteAllText(path, lineToFormatIntoJson);
    }
    // Put it all together
    public void SaveGame()
    {
        GetSelectedFilePath();
        GetDataToSave();
        SaveGameDataToJson(gameData, _filePath);
    }
    #endregion

    #region Load Game Data
    // Read from file
    GameSaveData LoadDataFromJson()
    {
        string loadedDataFromFile = File.ReadAllText(_filePath);
        return JsonUtility.FromJson<GameSaveData>(loadedDataFromFile);
    }
    // Set data from save to game
    void SendDataToGame()
    {
        if (!playerReference)
        {
            return;
        }
        playerReference.name = gameData.characterName;
        playerReference.transform.position = gameData.playerPosition;
        playerReference.transform.rotation = Quaternion.Euler(gameData.playerRotation);
    }

    // Put it all together
    public void LoadGame()
    {
        GetSelectedFilePath();
        gameData = LoadDataFromJson();
        SendDataToGame();
    }

    #endregion
}
