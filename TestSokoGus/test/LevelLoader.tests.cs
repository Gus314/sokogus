using SokoGus.Levels;
using Xunit;

namespace TestSokoGus
{
    public class LevelLoaderTests
    {
        [Fact]
        public void TestLoadLevel()
        {
            // Arrange
            var loader = new LevelLoader();
            var levelPath = "../../../../SokoGus/levels/1.txt";

            // Act
            var level = loader.LoadLevel(levelPath);

            // Assert
            Assert.NotNull(level);
        }
    }
}