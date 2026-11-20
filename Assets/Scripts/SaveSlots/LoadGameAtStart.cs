using UnityEngine;

public class LoadGameAtStart : MonoBehaviour
{
    public GameSaveAndLoad saveAndLoad;
    private void Awake()
    {
        if (saveAndLoad == null)
        {
            return;
        }
        saveAndLoad.LoadGame();
    }
}
