using System;
using System.IO;
using UnityEngine;

namespace AccertOne.Persistence
{
    public static class SaveSystem
    {
        private static string SaveDirectory => Path.Combine(Application.persistentDataPath, "AccertOne");

        public static string GetSavePath(string fileName)
        {
            return Path.Combine(SaveDirectory, fileName);
        }

        public static bool Exists(string fileName)
        {
            return File.Exists(GetSavePath(fileName));
        }

        public static T Load<T>(string fileName, Func<T> defaultFactory) where T : class
        {
            string path = GetSavePath(fileName);
            if (!File.Exists(path))
            {
                return defaultFactory();
            }

            try
            {
                string json = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return defaultFactory();
                }

                T loaded = JsonUtility.FromJson<T>(json);
                return loaded ?? defaultFactory();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to load '{fileName}': {ex.Message}. Falling back to defaults.");
                return defaultFactory();
            }
        }

        public static bool Save<T>(string fileName, T data)
        {
            if (data == null)
            {
                return false;
            }

            try
            {
                Directory.CreateDirectory(SaveDirectory);
                string targetPath = GetSavePath(fileName);
                string tempPath = targetPath + ".tmp";
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(tempPath, json);

                if (File.Exists(targetPath))
                {
                    File.Delete(targetPath);
                }

                File.Move(tempPath, targetPath);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] Failed to save '{fileName}': {ex.Message}");
                return false;
            }
        }

        public static void Delete(string fileName)
        {
            string path = GetSavePath(fileName);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
