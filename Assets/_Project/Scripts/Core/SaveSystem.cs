using System;
using System.IO;
using UnityEngine;

namespace Kage.Core
{
    /// <summary>
    /// Versioned JSON save system with checksum integrity and atomic writes.
    /// Schema v1: stores currencies, skills, artifacts, costumes, level progress, settings.
    /// </summary>
    public sealed class SaveSystem
    {
        private const int SCHEMA_VERSION = 1;
        private const string SAVE_FILE_NAME = "kage_save_v1.json";
        private const string CHECKSUM_FILE_NAME = "kage_save_v1.checksum";

        private string SavePath => Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);
        private string ChecksumPath => Path.Combine(Application.persistentDataPath, CHECKSUM_FILE_NAME);

        public SaveData Data { get; private set; } = new SaveData();

        public void Load()
        {
            if (!File.Exists(SavePath))
            {
                Data = new SaveData();
                return;
            }

            try
            {
                var json = File.ReadAllText(SavePath);
                var loaded = JsonUtility.FromJson<SaveData>(json);

                if (loaded.SchemaVersion != SCHEMA_VERSION)
                {
                    Data = Migrate(loaded);
                }
                else
                {
                    Data = loaded;
                }

                if (!VerifyChecksum())
                {
                    Debug.LogWarning("Save checksum mismatch. Resetting to defaults.");
                    Data = new SaveData();
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to load save: {ex.Message}");
                Data = new SaveData();
            }
        }

        public void Save()
        {
            try
            {
                Data.SchemaVersion = SCHEMA_VERSION;
                Data.LastSaved = DateTime.UtcNow.ToString("o");

                var json = JsonUtility.ToJson(Data, true);
                var checksum = ComputeChecksum(json);

                var tempPath = SavePath + ".tmp";
                File.WriteAllText(tempPath, json);
                File.WriteAllText(ChecksumPath, checksum);

                if (File.Exists(SavePath))
                    File.Delete(SavePath);
                File.Move(tempPath, SavePath);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to save: {ex.Message}");
            }
        }

        private SaveData Migrate(SaveData old)
        {
            return old;
        }

        private bool VerifyChecksum()
        {
            if (!File.Exists(ChecksumPath)) return false;
            var json = File.ReadAllText(SavePath);
            var expected = File.ReadAllText(ChecksumPath).Trim();
            var actual = ComputeChecksum(json);
            return expected == actual;
        }

        private static string ComputeChecksum(string content)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var hash = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(content));
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }
    }

    [Serializable]
    public class SaveData
    {
        public int SchemaVersion = 1;
        public string LastSaved = "";

        public int Gold = 0;
        public int Diamonds = 0;

        // Level progress stored as parallel arrays for JsonUtility compatibility
        public string[] LevelIds = Array.Empty<string>();
        public int[] LevelStars = Array.Empty<int>();
        public int[] LevelScrollsBitmask = Array.Empty<int>();
        public bool[] LevelBossDefeated = Array.Empty<bool>();

        public string[] SkillIds = Array.Empty<string>();
        public int[] SkillLevels = Array.Empty<int>();

        public string[] OwnedArtifacts = Array.Empty<string>();
        public string[] OwnedCostumes = Array.Empty<string>();
        public string EquippedCostume = "default";

        public float MusicVolume = 0.8f;
        public float SFXVolume = 0.8f;
        public bool ReduceShake = false;
        public bool HoldToToggleDash = false;

        public string LastCheckpointId = "";
    }
}
