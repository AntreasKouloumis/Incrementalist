using System.IO;
using NUnit.Framework;

namespace LudoGrade.Incrementalist.Tests
{
    public sealed class IncrementalSaveTests
    {
        private string _folder;

        [SetUp]
        public void SetUp()
        {
            _folder = Path.Combine(Path.GetTempPath(), "IncrementalistSaveTests_" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_folder);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_folder))
                Directory.Delete(_folder, true);
        }

        private static IncrementalSave Sample()
        {
            IncrementalSave save = new() { SavedAtUnixSeconds = 1_800_000_000, DoneUnits = 1234567.25, Currency = 0.1 + 0.2 };
            save.SetCount("magnet", 3);
            save.SetCount("sifter \"pro\"", 1);
            return save;
        }

        [Test]
        public void Codec_RoundTripsEveryField()
        {
            IncrementalSave original = Sample();
            Assert.IsTrue(SaveCodec.TryFromJson(SaveCodec.ToJson(original), out IncrementalSave loaded));
            Assert.AreEqual(original.SavedAtUnixSeconds, loaded.SavedAtUnixSeconds);
            Assert.AreEqual(original.DoneUnits, loaded.DoneUnits);
            Assert.AreEqual(original.Currency, loaded.Currency);
            Assert.AreEqual(3, loaded.CountOf("magnet"));
            Assert.AreEqual(1, loaded.CountOf("sifter \"pro\""));
            Assert.AreEqual(0, loaded.CountOf("unknown"));
        }

        [Test]
        public void Codec_RejectsBrokenAndNewerFiles()
        {
            Assert.IsFalse(SaveCodec.TryFromJson("{\"done\":12", out _));
            Assert.IsFalse(SaveCodec.TryFromJson("not json", out _));
            Assert.IsFalse(SaveCodec.TryFromJson("{\"version\":99,\"done\":1}", out _));
        }

        [Test]
        public void SetCount_UpdatesInsteadOfDuplicating()
        {
            IncrementalSave save = Sample();
            save.SetCount("magnet", 7);
            Assert.AreEqual(7, save.CountOf("magnet"));
            Assert.AreEqual(2, save.Owned.Count);
        }

        [Test]
        public void OfflineUnits_UsesTimeAwayAndIgnoresABackwardsClock()
        {
            IncrementalSave save = Sample();
            Assert.AreEqual(100 * 60 * 0.5, save.OfflineUnits(save.SavedAtUnixSeconds + 60, 100), 1e-9);
            Assert.AreEqual(0.0, save.OfflineUnits(save.SavedAtUnixSeconds - 3600, 100), 1e-9);
        }

        [Test]
        public void SaveFile_WritesReadsAndKeepsABackup()
        {
            string path = Path.Combine(_folder, "slot1.json");
            IncrementalSave first = Sample();
            SaveFile.Write(path, first);

            IncrementalSave second = Sample();
            second.DoneUnits = 2_000_000;
            SaveFile.Write(path, second);

            Assert.IsTrue(SaveFile.TryRead(path, out IncrementalSave loaded));
            Assert.AreEqual(2_000_000.0, loaded.DoneUnits);
            Assert.IsTrue(File.Exists(path + ".bak"));
            Assert.IsFalse(File.Exists(path + ".tmp"));
        }

        [Test]
        public void SaveFile_FallsBackToTheBackupWhenTheMainFileIsBroken()
        {
            string path = Path.Combine(_folder, "slot1.json");
            SaveFile.Write(path, Sample());
            IncrementalSave second = Sample();
            second.DoneUnits = 9;
            SaveFile.Write(path, second);
            File.WriteAllText(path, "{broken");

            Assert.IsTrue(SaveFile.TryRead(path, out IncrementalSave loaded));
            Assert.AreEqual(1234567.25, loaded.DoneUnits);
        }

        [Test]
        public void SaveFile_MissingFile_ReturnsFalse() => Assert.IsFalse(SaveFile.TryRead(Path.Combine(_folder, "none.json"), out _));
    }
}
