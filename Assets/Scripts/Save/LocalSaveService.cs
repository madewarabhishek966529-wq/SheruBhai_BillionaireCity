using System.IO;
using UnityEngine;

namespace SheruBhai.Save
{
    public static class LocalSaveService
    {
        private const string FileName = "sheru-save.json";
        private static string SavePath => Path.Combine(Application.persistentDataPath, FileName);

        public static bool Save(SaveData data)
        {
            if (data == null) return false;
            try
            {
                string json = JsonUtility.ToJson(data, true);
                string tempPath = SavePath + ".tmp";
                File.WriteAllText(tempPath, json);

                if (File.Exists(SavePath)) File.Delete(SavePath);
                File.Move(tempPath, SavePath);
                return true;
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Save failed: {ex.Message}");
                return false;
            }
        }

        public static SaveData Load()
        {
            try
            {
                if (!File.Exists(SavePath)) return null;
                return JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Load failed: {ex.Message}");
                return null;
            }
        }
    }
}
