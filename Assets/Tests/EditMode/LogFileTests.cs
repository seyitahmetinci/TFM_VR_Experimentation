using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;

namespace TFM.Shooter.Tests
{
    public class LogFileTests
    {
        private string folder;

        [SetUp]
        public void ChooseFolder()
        {
            // a new folder name inside the system's temp folder (not created yet)
            folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        }

        [TearDown]
        public void DeleteFolder()
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }

        [Test]
        public void AppendLine_WritesEachLineToAFileNamedWithTheDate()
        {
            // Arrange: a log created on 27 Nov 2026 at 11:30:05
            var createdAt = new DateTime(2026, 11, 27, 11, 30, 5);
            var log = new LogFile(folder, "reaction-time", createdAt, message => Assert.Fail(message));

            // Act: add the lines "first" and "second"
            log.AppendLine("first");
            log.AppendLine("second");

            // Assert: the correctly named file contains exactly those two lines
            var path = Path.Combine(folder, "reaction-time-20261127-113005.txt");
            var fileText = File.ReadAllText(path);
            string expected = "first\nsecond\n";
            Assert.AreEqual(expected, fileText);

        }

        [Test]
        public void Constructor_EmptyBaseName_UsesReactionTime()
        {
            // Arrange and Act: create a log using "   " as the base name
            var createdAt = new DateTime(2026, 11, 27, 11, 30, 5);
            var log = new LogFile(folder, "    ", createdAt, message => Assert.Fail(message));
            log.AppendLine("first");

            // Assert: File.Exists is true for the "reaction-time-..." path
            Assert.IsTrue(File.Exists(Path.Combine(folder,"reaction-time-20261127-113005.txt")));
        }

        [Test]
        public void Constructor_FolderCannotBeCreated_ReportsOneErrorAndKeepsGoing()
        {
            // Arrange: a FILE sits where the folder should be, so creation must fail
            Directory.CreateDirectory(folder);
            var blocker = Path.Combine(folder, "blocker");
            File.WriteAllText(blocker, "");
            var errors = new List<string>();
            var createdAt = new DateTime(2026, 11, 27, 11, 30, 5);

            // Act
            var log = new LogFile(blocker, "reaction-time", createdAt, errors.Add);
            log.AppendLine("first");

            // Assert: exactly one error was reported, and FilePath is null
            Assert.AreEqual(1, errors.Count);
            Assert.IsNull(log.FilePath);
        }
    }
}
