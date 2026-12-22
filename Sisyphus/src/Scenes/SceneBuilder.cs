namespace Sisyphus.Scenes
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using Sisyphus.Scenes;

    public static class SceneBuilder
    {
        private static List<string> ScenePaths = GetScenePaths();
        private static List<string> GetScenePaths()
        {
            var result = new List<string>();

            int i = 1;
            while (true)
            {
                var path = Path.Combine(AppContext.BaseDirectory, "scenes", $"{i}.txt");
                if (!System.IO.File.Exists(path))
                    break;
                result.Add(path);
                i++;
            }
            return result;
        }

        private static SceneLoader loader = new SceneLoader();

        private static int currentSceneIndex = 0;

        public static int SceneCount()
        {
            return ScenePaths.Count;
        }

        public static void SetCurrentScene(int sceneIndex)
        {
            if (sceneIndex >= 0 && sceneIndex < ScenePaths.Count)
                currentSceneIndex = sceneIndex;
        }

        public static int CurrentSceneIndex()
        {
            return currentSceneIndex;
        }

        public static Scene BuildScene()
        {
            if (currentSceneIndex >= ScenePaths.Count)
                currentSceneIndex = 0;

            var scene = loader.LoadScene(ScenePaths[currentSceneIndex]);
            currentSceneIndex++;
            return scene;
        }
    }
}