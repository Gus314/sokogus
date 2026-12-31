using Sisyphus.Levels;
using Sisyphus.Entities;
using Sisyphus.Utilities;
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

        [Fact]
        public void ShippedLevelsFitTheBoardDimensionsAndHaveOnePlayer()
        {
            var levelDirectory = Path.Combine(AppContext.BaseDirectory, "levels");
            var levelPaths = Directory.GetFiles(levelDirectory, "*.txt");

            Assert.NotEmpty(levelPaths);
            foreach (var levelPath in levelPaths)
            {
                var lines = File.ReadAllLines(levelPath);
                Assert.NotEmpty(lines);
                Assert.All(lines, line => Assert.True(line.Length <= lines[0].Length));
                Assert.Equal(1, lines.Sum(line => line.Count(character => character == '@')));

                var board = new LevelLoader().LoadLevel(levelPath);
                var playerCount = 0;
                for (var row = 0; row < board.Rows; row++)
                {
                    for (var column = 0; column < board.Cols; column++)
                    {
                        playerCount += board.GetEntitiesAt(row, column).Count(entity => entity is Player);
                    }
                }

                Assert.Equal(1, playerCount);
            }
        }

        [Fact]
        public void LoadLevelRejectsUnknownCharacters()
        {
            var path = Path.GetTempFileName();
            try
            {
                File.WriteAllLines(path, ["@?"]);

                var exception = Assert.Throws<Exception>(() => new LevelLoader().LoadLevel(path));

                Assert.Contains("Unknown character '?'", exception.Message);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}