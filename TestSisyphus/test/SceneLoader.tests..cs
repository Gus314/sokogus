using Sisyphus.Levels;
using Xunit;
using Sisyphus.Scenes;

namespace TestSisyphus
{
    public class SceneLoaderTests
    {
        [Fact]
        public void TestLoadScene()
        {
            // Arrange
            var loader = new SceneLoader();
            var levelPath = "../../../../Sisyphus/scenes/1.txt";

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
                var scene = SceneBuilder.BuildScene();
                Assert.NotNull(scene);
            }
            SceneBuilder.SetCurrentScene(0);
        }
    }
}