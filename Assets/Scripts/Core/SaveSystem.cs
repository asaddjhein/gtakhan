using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GTAKhan
{
    [Serializable]
    public class SaveData
    {
        public int version = GameConstants.SaveVersion;
        public string playerName = "KHAN";
        public int money = 50000;
        public int outfit = 0;
        public int currentMissionIndex = 0;
        public List<string> completedMissions = new List<string>();
        public List<string> ownedVehicles = new List<string> { GameConstants.StarterVehicleId };
        public string selectedVehicle = GameConstants.StarterVehicleId;
        public double playTimeSeconds = 0;
        public string lastSavedUtc = "";
    }

    /// <summary>
    /// JSON save file in Application.persistentDataPath. Writes a .bak copy first so a crash
    /// while saving can never destroy the previous save.
    /// </summary>
    public static class SaveSystem
    {
        public static SaveData Current { get; private set; }

        static string FilePath { get { return Path.Combine(Application.persistentDataPath, "gtakhan_save.json"); } }

        public static bool HasSave() { return File.Exists(FilePath) || File.Exists(FilePath + ".bak"); }

        /// <summary>Reads the save file into <see cref="Current"/>. Returns null if there is none or it is corrupt.</summary>
        public static SaveData Load()
        {
            string[] candidates = { FilePath, FilePath + ".bak" };
            for (int i = 0; i < candidates.Length; i++)
            {
                try
                {
                    if (!File.Exists(candidates[i])) continue;
                    SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(candidates[i]));
                    if (data == null) continue;
                    Migrate(data);
                    Current = data;
                    return data;
                }
                catch (Exception e)
                {
                    Debug.LogWarning("[Save] Could not read " + candidates[i] + ": " + e.Message);
                }
            }
            return null;
        }

        /// <summary>Returns the loaded save, loading it if needed, or a fresh in-memory profile (not yet written to disk).</summary>
        public static SaveData GetOrCreate()
        {
            if (Current != null) return Current;
            SaveData loaded = Load();
            if (loaded != null) return loaded;
            Current = new SaveData();
            return Current;
        }

        public static SaveData NewGame()
        {
            Current = new SaveData();
            Save();
            return Current;
        }

        public static void Save()
        {
            if (Current == null) return;
            try
            {
                Current.lastSavedUtc = DateTime.UtcNow.ToString("o");
                string json = JsonUtility.ToJson(Current, true);
                string tmp = FilePath + ".tmp";
                File.WriteAllText(tmp, json);
                if (File.Exists(FilePath))
                {
                    File.Copy(FilePath, FilePath + ".bak", true);
                    File.Delete(FilePath);
                }
                File.Move(tmp, FilePath);
            }
            catch (Exception e)
            {
                Debug.LogError("[Save] Failed to write save: " + e.Message);
            }
        }

        public static void Delete()
        {
            try
            {
                if (File.Exists(FilePath)) File.Delete(FilePath);
                if (File.Exists(FilePath + ".bak")) File.Delete(FilePath + ".bak");
                if (File.Exists(FilePath + ".tmp")) File.Delete(FilePath + ".tmp");
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Save] Delete failed: " + e.Message);
            }
            Current = null;
        }

        static void Migrate(SaveData d)
        {
            if (d.completedMissions == null) d.completedMissions = new List<string>();
            if (d.ownedVehicles == null) d.ownedVehicles = new List<string>();
            if (d.ownedVehicles.Count == 0) d.ownedVehicles.Add(GameConstants.StarterVehicleId);
            if (string.IsNullOrEmpty(d.selectedVehicle)) d.selectedVehicle = GameConstants.StarterVehicleId;
            if (d.outfit < 0) d.outfit = 0;
            d.version = GameConstants.SaveVersion;
        }
    }
}
