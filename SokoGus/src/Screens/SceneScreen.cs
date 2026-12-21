using SadConsole;
using SadConsole.Input;

namespace SokoGus;

public sealed class SceneScreen : GameScreenSurface
{
    public event Action? ContinueRequested;

    private Scene? scene;
    private int index = 0;

    public void Load(Scene scene, int sceneNumber, int sceneCount)
    {
        this.scene = scene;
        index = 0;
        Sounds.Play([(523, 55), (659, 55), (784, 55), (1047, 95)]);
        Draw();
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Enter))
        {
            index++;
            if (index >= scene.Entries.Count)
            {
                ContinueRequested?.Invoke();
            }
            else
            {
                Draw();
            }
            return true;
        }

        return base.ProcessKeyboard(keyboard);
    }

    private void Draw()
    {
        if (scene != null)
            DrawTo(Surface, scene, index);
    }

    public static void DrawTo(ICellSurface surface, Scene scene, int index)
    {
        ClearSurface(surface);

        Write(surface, 2, 2, scene.Entries[index].Portrait);
        Write(surface, 12, 2, scene.Entries[index].Name);
        Write(surface, 2, 4, scene.Entries[index].Dialogue);
        Write(surface, 2, 8, "Press Enter to continue.");
    }
}
