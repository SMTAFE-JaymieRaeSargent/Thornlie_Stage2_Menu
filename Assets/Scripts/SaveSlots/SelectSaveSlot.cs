using UnityEngine;
using System.IO;

public class SelectSaveSlot : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] string _selectedFilePath = $"{Application.dataPath}/SelectedSlot.json";
#else
[SerializeField] string _selectedFilePath = $"{Application.persistentDataPath}/SelectedSlot.json";
#endif

    public void SaveSelectedPath(string saveSlotName)
    {
        File.WriteAllText(_selectedFilePath, saveSlotName);
    }
}
