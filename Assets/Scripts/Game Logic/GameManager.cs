using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public Action<GameSave> OnSave;
    public Action<GameSave> OnLoad;

    [SerializeField] private ScriptableRegistry scriptableRegistry;
    private GameSave currentSave;

    public string pendingLoadSlot;
    public bool startNewGame = false;

    public ScriptableRegistry ScriptableRegistry => scriptableRegistry;

    public void Save(string name)
    {
        if (currentSave == null)
        {
            currentSave = new GameSave(name);
        }

        OnSave?.Invoke(currentSave);

        SaveManager.Save(currentSave, currentSave.saveName);
    }

    public void Load(string name)
    {
        var result = SaveManager.Load<GameSave>(name);
        if (result.status == SaveManager.LoadResult<GameSave>.EStatus.SUCCESS)
        {
            currentSave = result.loadedObject as GameSave;
            OnLoad?.Invoke(result.loadedObject);
        }
        else
        {
            currentSave = new GameSave(name);
        }
    }

    public void DeleteSave(string saveSlot)
    {
        string savePath = Path.Combine(Application.persistentDataPath, "Saves", saveSlot + ".save");
        Debug.Log("Trying to delete: " + savePath);

        if (File.Exists(savePath))
        {
            File.Delete(savePath);
        }

    }
}
    [Serializable]
    public class GameSave
    {
        public Vector2 playerPos;
        public Vector2 enemyPos;
        public string scene;
        public float currentHealth;
        public float currentHealthbarValue;
        public List<string> items;
        public string saveName;

        public int waveCount;
        public float waveTimer;
        public bool isBossTime;
        public float spawnDelay;
        public float delayBetweenWaves;
        public float bossAmount;


        public GameSave(string name) { saveName = name; }

        public string ConvertItemToString(SerializedScriptableObject scriptableObject)
        {
            return scriptableObject.ID;
        }

        public ScriptableObject ConvertIDToItem(string itemID)
        {
            return GameManager.Instance.ScriptableRegistry.FindScriptableObject(itemID);
        }
    }

