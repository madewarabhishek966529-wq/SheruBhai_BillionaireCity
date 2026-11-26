using System.IO;
using NUnit.Framework;
using UnityEngine;
using SheruBhai.Core;
using SheruBhai.Economy;

namespace SheruBhai.Tests.EditMode
{
    public class UserPreferencesAndWalletTests
    {
        private string tempDir;

        [SetUp]
        public void SetUp()
        {
            tempDir = Path.Combine(Path.GetTempPath(), "SheruBhaiPrefsTests_" + Path.GetRandomFileName());
            Directory.CreateDirectory(tempDir);
            UserPreferencesService.SetStorageDirectoryForTests(tempDir);
        }

        [TearDown]
        public void TearDown()
        {
            UserPreferencesService.SetStorageDirectoryForTests(null);
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }

        [Test]
        public void PreferencesSaveAndLoad_ClampsAndPersists()
        {
            var data = new UserPreferencesData
            {
                lookSensitivity = 99f,
                controlScale = 0.1f,
                controlOpacity = 2f,
                qualityLevel = 5,
                targetFrameRate = 120,
                invertY = true
            };

            Assert.IsTrue(UserPreferencesService.Save(data));
            UserPreferencesService.SetStorageDirectoryForTests(tempDir);
            UserPreferencesData loaded = UserPreferencesService.Load();

            Assert.That(loaded.lookSensitivity, Is.EqualTo(3.0f).Within(0.001f));
            Assert.That(loaded.controlScale, Is.EqualTo(0.75f).Within(0.001f));
            Assert.That(loaded.controlOpacity, Is.EqualTo(1.0f).Within(0.001f));
            Assert.AreEqual(2, loaded.qualityLevel);
            Assert.AreEqual(60, loaded.targetFrameRate);
            Assert.IsTrue(loaded.invertY);
        }

        [Test]
        public void PreferencesLoad_CorruptPrimaryFile_RecoversFromBackup()
        {
            var valid = new UserPreferencesData { lookSensitivity = 1.75f, qualityLevel = 0 };
            Assert.IsTrue(UserPreferencesService.Save(valid));

            valid.lookSensitivity = 2.25f;
            Assert.IsTrue(UserPreferencesService.Save(valid));

            string primaryPath = Path.Combine(tempDir, "sheru-prefs.json");
            File.WriteAllText(primaryPath, "{ corrupt json");

            UserPreferencesService.SetStorageDirectoryForTests(tempDir);
            UserPreferencesData recovered = UserPreferencesService.Load();

            Assert.That(recovered.lookSensitivity, Is.EqualTo(1.75f).Within(0.001f));
        }

        [Test]
        public void Wallet_RejectsNegativeAndUnaffordableTransactions()
        {
            var go = new GameObject("WalletTest");
            try
            {
                Wallet wallet = go.AddComponent<Wallet>();
                long initialCash = wallet.Cash;

                Assert.IsFalse(wallet.TryGiveCash(-100));
                Assert.IsFalse(wallet.TryGiveCash(0));
                Assert.IsFalse(wallet.TryGiveCash(initialCash + 1));
                Assert.AreEqual(initialCash, wallet.Cash);

                Assert.IsTrue(wallet.TryGiveCash(5000));
                Assert.AreEqual(initialCash - 5000, wallet.Cash);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
