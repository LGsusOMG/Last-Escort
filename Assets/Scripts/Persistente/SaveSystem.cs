using UnityEngine;
using System.IO;

public static class SaveSystem
{
    private static string path = Application.persistentDataPath + "/playerdata.json";

    public static void SavePlayer(PlayerData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);

        Debug.Log("Datos guardados en: " + path);
    }

    public static PlayerData LoadPlayer()
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);

            Debug.Log("Datos cargados en: " + path);
            return data;
        }
        else
        {
            Debug.Log("No existe archivo, creando datos nuevos.");

            return new PlayerData
            {
                xp = 0,
                level = 1
            };
        }
    }
}
