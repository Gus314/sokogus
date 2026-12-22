using SadConsole;
using SadConsole.Input;

namespace Sisyphus;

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
            numChars = 0;
            index++;
            if (index >= scene.Entries.Count)
            {
                ContinueRequested?.Invoke();
            }
            else
            {
                lastCharTime = TimeSpan.Zero;
                Draw();
            }
            return true;
        }

        return base.ProcessKeyboard(keyboard);
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);
        lastCharTime += delta;
        if (lastCharTime >= TimeSpan.FromMilliseconds(50))
        {
            lastCharTime = TimeSpan.Zero;
            if (scene != null && index < scene.Entries.Count)
            {
                if (numChars < scene.Entries[index].Dialogue.Length)
                {
                    numChars++;
                    var rng = Random.Shared;
                    var typing = new List<(int Freq, int Ms)>();

                    typing.Add((rng.Next(1100, 1500), rng.Next(10, 18)));
                    Sounds.Play(typing);
                }
            }
        }
        Draw();
    }

    private TimeSpan lastCharTime = TimeSpan.Zero;

    private int numChars = 0;

    private void Draw()
    {
        if (scene != null)
        {
            DrawTo(Surface, scene, index, numChars);
        }
    }

    public static void DrawTo(ICellSurface surface, Scene scene, int index, int numChars)
    {
        ClearSurface(surface);

        Write(surface, 2, 2, scene.Entries[index].Portrait);
        Write(surface, 12, 2, scene.Entries[index].Name);

        var trimmedDialogue = scene.Entries[index].Dialogue.Substring(0, Math.Min(numChars, scene.Entries[index].Dialogue.Length));
        Write(surface, 2, 4, trimmedDialogue);

        if (numChars >= scene.Entries[index].Dialogue.Length)
            Write(surface, 2, 8, "Press Enter to continue.");
    }
}
