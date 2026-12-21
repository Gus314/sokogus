using SokoGus.Levels;
using Xunit;
using SokoGus.Scenes;

namespace TestSokoGus
{
    public class SceneLoaderTests
    {
        [Fact]
        public void TestLoadScene()
        {
            // Arrange
            var loader = new SceneLoader();
            var levelPath = "../../../../SokoGus/scenes/1.txt";

            // Act
            var level = loader.LoadScene(levelPath);

            // Assert
            Assert.NotNull(level);
        }

        [Fact]
        public void GameScenesAreAvailableFromTheApplicationDirectory()
        {
            SceneBuilder.SetCurrentScene(0);
            for (int i = 0; i < SceneBuilder.SceneCount(); i++)
            {
                var scene = SceneBuilder.BuildScene($"../../../../SokoGus/scenes/{i + 1}.txt");
                Assert.NotNull(scene);
            }
            SceneBuilder.SetCurrentScene(0);
        }
    }
}