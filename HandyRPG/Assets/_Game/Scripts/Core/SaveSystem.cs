using UnityEngine;
using System.IO;
using Newtonsoft.Json;
using HandyRPG.Data;

namespace HandyRPG.Core
{
    /// <summary>
    /// SaveSystem mit JSON-Serialisierung und einfacher XOR-Verschlüsselung.
    /// Speichert eine Hauptdatei und ein Backup.
    /// </summary>
    public static class SaveSystem
    {
        private static readonly string SavePath = Path.Combine(Application.persistentDataPath, "save.json");
        private static readonly string BackupPath = Path.Combine(Application.persistentDataPath, "save_backup.json");
        private static readonly byte XOR_KEY = 0xAB; // Einfache XOR-Encryption (nicht sicher, aber ausreichend gegen casual cheating)

        public static void Save(SaveData data)
        {
            try
            {
                // Aktualisiere Timestamp
                data.lastSaveTimestamp = System.DateTime.UtcNow.Ticks;

                // Backup alte Datei
                if (File.Exists(SavePath))
                {
                    File.Copy(SavePath, BackupPath, overwrite: true);
                }

                // Serialisiere zu JSON
                string json = JsonConvert.SerializeObject(data, Formatting.Indented);

                // Einfache XOR-Verschlüsselung
                byte[] encrypted = EncryptXOR(json);

                // Schreibe
                File.WriteAllBytes(SavePath, encrypted);
                Debug.Log($"[SaveSystem] Saved to {SavePath}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[SaveSystem] Error saving: {e.Message}");
            }
        }

        public static SaveData Load()
        {
            try
            {
                if (!File.Exists(SavePath))
                {
                    Debug.Log("[SaveSystem] No save file found.");
                    return null;
                }

                // Lese und entschlüssele
                byte[] encrypted = File.ReadAllBytes(SavePath);
                string json = DecryptXOR(encrypted);

                // Deserialisiere
                SaveData data = JsonConvert.DeserializeObject<SaveData>(json);
                Debug.Log($"[SaveSystem] Loaded from {SavePath}");
                return data;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[SaveSystem] Error loading: {e.Message}. Trying backup...");
                return LoadBackup();
            }
        }

        private static SaveData LoadBackup()
        {
            try
            {
                if (!File.Exists(BackupPath))
                {
                    Debug.Log("[SaveSystem] No backup file found.");
                    return null;
                }

                byte[] encrypted = File.ReadAllBytes(BackupPath);
                string json = DecryptXOR(encrypted);
                SaveData data = JsonConvert.DeserializeObject<SaveData>(json);
                Debug.Log($"[SaveSystem] Loaded from backup {BackupPath}");
                return data;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[SaveSystem] Error loading backup: {e.Message}");
                return null;
            }
        }

        public static void Delete()
        {
            if (File.Exists(SavePath))
                File.Delete(SavePath);
            if (File.Exists(BackupPath))
                File.Delete(BackupPath);
            Debug.Log("[SaveSystem] Save files deleted.");
        }

        private static byte[] EncryptXOR(string text)
        {
            byte[] data = System.Text.Encoding.UTF8.GetBytes(text);
            for (int i = 0; i < data.Length; i++)
            {
                data[i] ^= XOR_KEY;
            }
            return data;
        }

        private static string DecryptXOR(byte[] data)
        {
            byte[] decrypted = new byte[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                decrypted[i] = (byte)(data[i] ^ XOR_KEY);
            }
            return System.Text.Encoding.UTF8.GetString(decrypted);
        }
    }
}
