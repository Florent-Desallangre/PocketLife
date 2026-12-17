using System;
using System.IO;

namespace LifeSimulation.Simulation
{
    [Serializable]
    public sealed class SavedGame
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public int day = 1;
        public int hour = 8;
        public int minute;
        public float hunger = Needs.StartHunger;
        public float energy = Needs.StartEnergy;
        public float clockSpeed = 1f;
        public int coins = Wallet.StartCoins;
        public float lastRestHour = -100f;
        public int lastMailDay;
        public SavedRelation[] relations;
        public string[] collected;

        public string ToJson()
        {
            version = CurrentVersion;
            return JsonUtilityAdapter.ToJson(this);
        }

        public static SavedGame FromJson(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                return null;
            }

            try
            {
                var data = JsonUtilityAdapter.FromJson(json);
                if (data == null || data.version != CurrentVersion || data.day < 1)
                {
                    return null;
                }

                return data;
            }
            catch (System.Exception)
            {
                return null;
            }
        }
    }

    public static class JsonUtilityAdapter
    {
        public static string ToJson(SavedGame game)
        {
            return UnityEngine.JsonUtility.ToJson(game);
        }

        public static SavedGame FromJson(string json)
        {
            return UnityEngine.JsonUtility.FromJson<SavedGame>(json);
        }
    }

    public static class SaveFiles
    {
        public static void WriteAtomic(string path, string json)
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var temporary = path + ".tmp";
            File.WriteAllText(temporary, json);
            if (File.Exists(path))
            {
                File.Replace(temporary, path, path + ".bak");
            }
            else
            {
                File.Move(temporary, path);
            }
        }

        public static string ReadText(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                return null;
            }

            return File.ReadAllText(path);
        }

        public static void Quarantine(string path)
        {
            if (!File.Exists(path))
            {
                return;
            }

            var invalid = path + ".invalid";
            if (File.Exists(invalid))
            {
                File.Delete(invalid);
            }

            File.Move(path, invalid);
        }
    }
}
