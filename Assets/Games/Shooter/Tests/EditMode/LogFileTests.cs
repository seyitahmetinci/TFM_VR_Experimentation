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
        public void AppendLine_WritesEachLineToTheFileWithTheGivenName()
        {
            // Arrange: a log with the name "Shooter(P1)-20261127-113005-log.txt"
            var log = new LogFile(folder, "Shooter(P1)-20261127-113005-log.txt", message => Assert.Fail(message));

            // Act: add the lines "first" and "second"
            log.AppendLine("first");
            log.AppendLine("second");

            // Assert: the file with that name contains exactly those two lines
            var path = Path.Combine(folder, "Shooter(P1)-20261127-113005-log.txt");
            var fileText = File.ReadAllText(path);
            string expected = "first\nsecond\n";
            Assert.AreEqual(expected, fileText);
        }

        [Test]
        public void Constructor_CreatesAnEmptyFileRightAway()
        {
            // Arrange and Act: create a log and write nothing
            var log = new LogFile(folder, "Shooter(P1)-20261127-113005-log.txt", message => Assert.Fail(message));

            // Assert: the file exists and is empty
            Assert.AreEqual(Path.Combine(folder, "Shooter(P1)-20261127-113005-log.txt"), log.FilePath);
            Assert.AreEqual("", File.ReadAllText(log.FilePath));
        }

        [Test]
        public void Constructor_FolderCannotBeCreated_ReportsOneErrorAndKeepsGoing()
        {
            // Arrange: a FILE sits where the folder should be, so creation must fail
            Directory.CreateDirectory(folder);
            var blocker = Path.Combine(folder, "blocker");
            File.WriteAllText(blocker, "");
            var errors = new List<string>();

            // Act
            var log = new LogFile(blocker, "Shooter(P1)-20261127-113005-log.txt", errors.Add);
            log.AppendLine("first");

            // Assert: exactly one error was reported, and FilePath is null
            Assert.AreEqual(1, errors.Count);
            Assert.IsNull(log.FilePath);
        }
    }
}
