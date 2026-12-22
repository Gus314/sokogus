using Sisyphus.Levels;
using Xunit;

namespace TestSisyphus
{
    public class LevelLoaderTests
    {
        [Fact]
        public void TestLoadLevel()
        {
            // Arrange
            var loader = new LevelLoader();
            var levelPath = "../../../../Sisyphus/levels/1.txt";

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