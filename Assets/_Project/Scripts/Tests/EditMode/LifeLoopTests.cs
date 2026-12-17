using System.IO;
using LifeSimulation.Simulation;
using LifeSimulation.World;
using NUnit.Framework;

namespace LifeSimulation.Tests
{
    public sealed class LifeLoopTests
    {
        [Test]
        public void GreetGainsShrinkAndThenStop()
        {
            var relations = new Relations();
            var first = relations.Greet("npc_01", "Famille Moreau", 1f);
            var blocked = relations.Greet("npc_01", "Famille Moreau", 1.05f);
            var second = relations.Greet("npc_01", "Famille Moreau", 1.2f);

            Assert.AreEqual(8f, first.Affinity);
            Assert.IsFalse(blocked.Gained);
            Assert.AreEqual(8f, blocked.Affinity);
            Assert.AreEqual("On s'est déjà dit bonjour.", blocked.Line);
            Assert.AreEqual(12f, second.Affinity);
            Assert.AreEqual("Connaissance", second.Level);
        }

        [Test]
        public void AffinityStaysInsideItsRangeAndUnknownProfilesStillSpeak()
        {
            var relations = new Relations();
            var rows = new[]
            {
                new SavedRelation { id = "npc_09", affinity = 99f, greets = 0, lastGreetHour = -100f },
                new SavedRelation { id = "npc_10", affinity = -150f, greets = 0, lastGreetHour = -100f }
            };
            relations.Import(rows);

            var warm = relations.Greet("npc_09", "Bibliothécaire", 3f);
            Assert.AreEqual(100f, warm.Affinity);
            Assert.AreEqual(-100f, relations.Affinity("npc_10"));
            Assert.AreEqual("Conflit", Relations.Level(-20f));
            Assert.AreEqual("Bonjour.", Dialogue.Greet("Inconnu", "Inconnu", false));
        }

        [Test]
        public void LampsStayDarkAtNoonAndGlowAtNight()
        {
            Assert.AreEqual(0f, StreetLampGlow.Strength(1f));
            Assert.Less(StreetLampGlow.Emission(1f).maxColorComponent, 0.05f);
            Assert.Greater(StreetLampGlow.Emission(0f).maxColorComponent, 1f);
        }

        [Test]
        public void WalletRefusesANegativeBalanceAndAPickupIsOnce()
        {
            var wallet = new Wallet();
            Assert.IsFalse(wallet.TrySpend(600));
            Assert.AreEqual(500, wallet.Coins);
            Assert.IsTrue(wallet.TrySpend(100));
            Assert.AreEqual(400, wallet.Coins);
            wallet.Receive(-10);
            Assert.AreEqual(400, wallet.Coins);
        }

        [Test]
        public void SaveRoundTripsAndRejectsACorruptFile()
        {
            var directory = Path.Combine(Path.GetTempPath(), "pocketlife-save-" + Path.GetRandomFileName());
            Directory.CreateDirectory(directory);
            var path = Path.Combine(directory, "autosave.json");
            try
            {
                var game = new SavedGame
                {
                    day = 2,
                    hour = 9,
                    minute = 15,
                    hunger = 40f,
                    energy = 70f,
                    coins = 520,
                    lastRestHour = 3.5f,
                    lastMailDay = 2,
                    clockSpeed = 2f,
                    relations = new[] { new SavedRelation { id = "npc_01", affinity = 12f, greets = 2, lastGreetHour = 1.2f } },
                    collected = new[] { "coin_yard" }
                };
                SaveFiles.WriteAtomic(path, game.ToJson());
                var loaded = SavedGame.FromJson(SaveFiles.ReadText(path));
                Assert.AreEqual(2, loaded.day);
                Assert.AreEqual(520, loaded.coins);
                Assert.AreEqual(3.5f, loaded.lastRestHour, 0.001f);
                Assert.AreEqual(2, loaded.lastMailDay);
                Assert.AreEqual("npc_01", loaded.relations[0].id);
                Assert.AreEqual("coin_yard", loaded.collected[0]);

                File.WriteAllText(path, "{not json");
                Assert.IsNull(SavedGame.FromJson(SaveFiles.ReadText(path)));
                SaveFiles.Quarantine(path);
                Assert.IsFalse(File.Exists(path));
                Assert.IsTrue(File.Exists(path + ".invalid"));
            }
            finally
            {
                if (Directory.Exists(directory))
                {
                    Directory.Delete(directory, true);
                }
            }
        }
    }
}
