using Newtonsoft.Json;
using System;
using System.IO;
using UnityEngine;
using static Constants;

public class Save : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    private static bool isWebBuild = true;
#else
    private static bool isWebBuild = false;
#endif

    public static SaveData myGlobalSaveData;
    private static string saveFilePath;

    private static readonly JsonSerializerSettings saveSettings = new JsonSerializerSettings
    {
        TypeNameHandling = TypeNameHandling.Auto
    };

    private void Start()
    {
        DontDestroyOnLoad(gameObject);

        saveFilePath = isWebBuild ? "/idbfs/" : Application.persistentDataPath + "/";
    }

    public static void SaveMyData()
    {
        GameObject.Find("Player Canvas").GetComponent<PlayerUIHandler>().ShowSaveText();
        SaveFile("saveFile_craftyCasting.json", myGlobalSaveData);
    }

    public static bool LoadMyData()
    {
        return LoadFile("saveFile_craftyCasting.json");
    }

    public static void LoadNewData()
    {
        myGlobalSaveData = new SaveData();
        PlayerInventory.SetupStartingInventory();
        SaveFile("saveFile_craftyCasting.json", myGlobalSaveData);
    }

    private static void SaveFile(string fileName, SaveData data)
    {
        Debug.Log("Saving file " + fileName);
        File.WriteAllText(saveFilePath + fileName, JsonConvert.SerializeObject(data, saveSettings));
    }

    private static bool LoadFile(string fileName)
    {
        string fullPath = saveFilePath + fileName;
        if (File.Exists(fullPath))
        {
            myGlobalSaveData = JsonConvert.DeserializeObject<SaveData>(File.ReadAllText(fullPath), saveSettings);
            ValidateExistingSaveData();
            Debug.Log("Opening existing save file: " + fullPath);
            return true;
        }
        else
        {
            Debug.Log("Creating new save file");
            LoadNewData();
            return false;
        }
    }

    private static void ValidateExistingSaveData()
    {
        foreach (FishType fish in Enum.GetValues(typeof(FishType)))
        {
            if (!myGlobalSaveData.countOfFish.ContainsKey(fish))
            {
                myGlobalSaveData.countOfFish.Add(fish, 0);
                SaveMyData();
            }
        }
    }

    public static void DeleteFile(string fileName)
    {
        string fullPath = saveFilePath + fileName;
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            Debug.Log("Deleted save file: " + fullPath);
        }
        else
        {
            Debug.Log("Tried to delete save file, but it does not exist: " + fullPath);
        }
    }
}