using System.Collections.Generic;
using System.IO;
using LifeSimulation.Input;
using UnityEngine;

namespace LifeSimulation.Simulation
{
    [DefaultExecutionOrder(20)]
    public sealed class NeighborhoodSimulation : MonoBehaviour
    {
        public const float AutosaveSeconds = 30f;

        public GameClock Clock { get; private set; }
        public Needs Needs { get; private set; }
        public Relations Relations { get; private set; }
        public Wallet Wallet { get; private set; }

        GameplayInput input;
        public const float RestCooldownHours = 0.25f;
        public const float RestEnergy = 12f;

        readonly List<string> collected = new List<string>();
        float lastRestHour = -100f;
        int lastMailDay;
        string autoPath;
        string manualPath;
        float autosaveTimer;

        void Awake()
        {
            Clock = new GameClock();
            Needs = new Needs();
            Relations = new Relations();
            Wallet = new Wallet();
            input = GetComponent<GameplayInput>();
            autoPath = Path.Combine(Application.persistentDataPath, "autosave.json");
            manualPath = Path.Combine(Application.persistentDataPath, "manual.json");
            Load();
            if (GetComponent<DayNightLight>() == null)
            {
                gameObject.AddComponent<DayNightLight>();
            }
        }

        void Update()
        {
            if (Clock == null || Needs == null)
            {
                return;
            }

            var hours = Clock.Advance(Time.unscaledDeltaTime);
            Needs.Tick(hours, input != null && input.Sprint);
            autosaveTimer += Time.unscaledDeltaTime;
            if (autosaveTimer >= AutosaveSeconds)
            {
                autosaveTimer = 0f;
                Write(autoPath);
            }
        }

        public bool CollectMail()
        {
            if (Clock == null || Wallet == null || Clock.Day <= lastMailDay)
            {
                return false;
            }

            lastMailDay = Clock.Day;
            Wallet.Receive(25);
            Write(autoPath);
            return true;
        }

        public bool Rest()
        {
            if (Needs == null || Clock == null || Needs.Energy >= Needs.Max - 0.01f)
            {
                return false;
            }

            if (Clock.TotalHours - lastRestHour < RestCooldownHours)
            {
                return false;
            }

            lastRestHour = Clock.TotalHours;
            Needs.Restore(Needs.Hunger, Mathf.Min(Needs.Max, Needs.Energy + RestEnergy));
            Write(autoPath);
            return true;
        }

        public bool BuyDrink()
        {
            if (Wallet == null || Needs == null || Needs.Energy >= Needs.Max - 0.01f || !Wallet.TrySpend(20))
            {
                return false;
            }

            Needs.Restore(Needs.Hunger, Mathf.Min(Needs.Max, Needs.Energy + 15f));
            Write(autoPath);
            return true;
        }

        public bool BuySnack()
        {
            if (Wallet == null || Needs == null || !Wallet.TrySpend(15))
            {
                return false;
            }

            Needs.Eat();
            Write(autoPath);
            return true;
        }

        public void Eat()
        {
            if (Needs == null)
            {
                return;
            }

            Needs.Eat();
            Write(autoPath);
        }

        public void Sleep()
        {
            if (Needs == null || Clock == null)
            {
                return;
            }

            Needs.Sleep();
            Clock.AdvanceGameHours(Needs.SleepHours);
            Write(autoPath);
        }

        public GreetResult Greet(string id, string profile)
        {
            var result = Relations.Greet(id, profile, Clock.TotalHours);
            if (result.Gained)
            {
                Write(autoPath);
            }

            return result;
        }

        public bool IsCollected(string id)
        {
            return !string.IsNullOrEmpty(id) && collected.Contains(id);
        }

        public bool Collect(string id, int value)
        {
            if (IsCollected(id))
            {
                return false;
            }

            collected.Add(id);
            Wallet.Receive(value);
            Write(autoPath);
            return true;
        }

        public void SaveManual()
        {
            var json = Capture().ToJson();
            SaveFiles.WriteAtomic(manualPath, json);
            SaveFiles.WriteAtomic(autoPath, json);
        }

        void Load()
        {
            var data = ReadBest();
            if (data == null)
            {
                return;
            }

            Clock = new GameClock(data.day, data.hour, data.minute);
            Clock.SetSpeed(data.clockSpeed);
            Needs.Restore(data.hunger, data.energy);
            Wallet.Restore(data.coins);
            lastRestHour = data.lastRestHour;
            lastMailDay = data.lastMailDay;
            Relations.Import(data.relations);
            collected.Clear();
            if (data.collected != null)
            {
                foreach (var id in data.collected)
                {
                    if (!string.IsNullOrEmpty(id))
                    {
                        collected.Add(id);
                    }
                }
            }
        }

        SavedGame ReadBest()
        {
            var auto = ReadSlot(autoPath);
            var manual = ReadSlot(manualPath);
            if (auto == null)
            {
                return manual;
            }

            if (manual == null)
            {
                return auto;
            }

            return File.GetLastWriteTimeUtc(manualPath) > File.GetLastWriteTimeUtc(autoPath) ? manual : auto;
        }

        SavedGame ReadSlot(string path)
        {
            var json = SaveFiles.ReadText(path);
            var data = SavedGame.FromJson(json);
            if (json != null && data == null)
            {
                SaveFiles.Quarantine(path);
            }

            return data;
        }

        void Write(string path)
        {
            SaveFiles.WriteAtomic(path, Capture().ToJson());
        }

        SavedGame Capture()
        {
            return new SavedGame
            {
                day = Clock.Day,
                hour = Clock.Hour,
                minute = Clock.Minute,
                hunger = Needs.Hunger,
                energy = Needs.Energy,
                clockSpeed = Clock.Speed,
                coins = Wallet.Coins,
                lastRestHour = lastRestHour,
                lastMailDay = lastMailDay,
                relations = Relations.Export(),
                collected = collected.ToArray()
            };
        }
    }
}
