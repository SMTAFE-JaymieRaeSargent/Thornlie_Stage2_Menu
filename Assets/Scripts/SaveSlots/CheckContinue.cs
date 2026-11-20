using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class CheckContinue : MonoBehaviour
{
    public Button toggleButton;
    public string fileName;
    string _selectedFilePath; 

    void OnEnable()
    {
#if UNITY_EDITOR
         _selectedFilePath = $"{Application.dataPath}/{fileName}.json";
#else
     _selectedFilePath = $"{Application.persistentDataPath}/{fileName}.json";
#endif
        if (File.Exists(_selectedFilePath))
        {
            toggleButton.interactable = true;
        }
        else
        {
            toggleButton.interactable = false;
        }
    }
}

