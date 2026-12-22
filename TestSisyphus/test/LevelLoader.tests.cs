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

        [Fact]
        public void GameLevelsAreAvailableFromTheApplicationDirectory()
        {
            LevelBuilder.SetCurrentLevel(0);
            for (int i = 0; i < LevelBuilder.LevelCount(); i++)
            {
                var board = LevelBuilder.BuildLevel();
                Assert.True(board.Rows > 0);
                Assert.True(board.Cols > 0);
            }
            LevelBuilder.SetCurrentLevel(0);
        }
    }
}