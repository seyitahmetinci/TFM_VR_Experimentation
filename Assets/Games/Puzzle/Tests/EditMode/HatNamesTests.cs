using NUnit.Framework;

namespace TFM.Puzzle.Tests
{
    public class HatNamesTests
    {
        [Test]
        public void Clean_NameWithClone_RemovesTheClone()
        {
            //Arrange
            string hatName = "Crown(Clone)";
            //Act
            var cleaned = HatNames.Clean(hatName);
            //Assert
            Assert.AreEqual("Crown", cleaned);
        }
        [Test]
        public void Clean_NameWithSpacesAround_RemovesTheSpaces()
        {
            //Arrange
            string hatName = " Crown(Clone) ";
            //Act
            var cleaned = HatNames.Clean(hatName);
            //Assert
            Assert.AreEqual("Crown", cleaned);
        }
       
    }
}
