using System;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using System.IO;
using JsonUtility = UnityEngine.JsonUtility;

public class MainManager : MonoBehaviour
{
    public static MainManager Instance;

    public Building PlayerBuilding;

    public UnityEngine.Color TeamColor;

    // Instance of the nested SaveData class so other classes can access save/load via MainManager.Instance.saveData
    public SaveData saveData = new SaveData();

    private void Awake()
    {
     if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
    
        Instance = this;
        DontDestroyOnLoad(gameObject);
        saveData.Load();
    }


    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

[System.Serializable]
    public class SaveData
    {
        public UnityEngine.Color TeamColor;
        public void Save()
        {
            SaveData data = new SaveData();
            data.TeamColor = MainManager.Instance.TeamColor;
            string json = JsonUtility.ToJson(data);

            File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
        }
        public void Load()
        {
            string path = Application.persistentDataPath + "/savefile.json";
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                SaveData data = JsonUtility.FromJson<SaveData>(json);

                MainManager.Instance.TeamColor = data.TeamColor;
            }

        }
    }
}