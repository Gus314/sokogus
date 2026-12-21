using SadConsole;
using SadConsole.Input;
using SadRogue.Primitives;
using SokoGus.Levels;
using MonoKeys = Microsoft.Xna.Framework.Input.Keys;

namespace SokoGus;

public sealed class GameScreen : SadConsole.Console
{
    public const int ScreenWidth = 64;
    public const int ScreenHeight = 24;

    private enum State { Menu, LevelIntro, Playing, LevelComplete, GameComplete }

    private State state = State.Menu;
    private Board? board;
    private TimeSpan stateTime;

    public GameScreen() : base(ScreenWidth, ScreenHeight)
    {
        UseKeyboard = true;
        LevelBuilder.SetCurrentLevel(0);
        Sounds.Initialize();
        Sounds.Play([(523, 100), (659, 100), (784, 100), (659, 100), (698, 100),
            (880, 100), (784, 180), (659, 90), (784, 90), (1047, 320)]);
        Draw();
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);
        stateTime += delta;

        if (state == State.LevelIntro && stateTime >= TimeSpan.FromSeconds(1))
        {
            state = State.Playing;
            Draw();
        }
        else if (state == State.LevelComplete && stateTime >= TimeSpan.FromSeconds(3))
        {
            StartNextLevel();
        }
        else if (state == State.GameComplete && stateTime >= TimeSpan.FromSeconds(3))
        {
            GameHost.Instance.Stop();
        }
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Q) || keyboard.IsKeyPressed(Keys.Escape))
        {
            GameHost.Instance.Stop();
            return true;
        }

        if (keyboard.IsKeyPressed(Keys.S))
        {
            if (state == State.Menu)
                StartNextLevel();
            if (state == State.GameComplete)
                return true;
            StartNextLevel();
            return true;
        }

        if (keyboard.IsKeyPressed(Keys.R) && state != State.Menu && state != State.GameComplete)
        {
            RestartLevel();
            return true;
        }

        if (state == State.Menu)
        {
            if (stateTime >= TimeSpan.FromMilliseconds(1500) && keyboard.HasKeysPressed)
            {
                StartNextLevel();
                return true;
            }
            return base.ProcessKeyboard(keyboard);
        }

        if (state != State.Playing || board == null)
            return base.ProcessKeyboard(keyboard);

        MonoKeys? key = null;
        if (keyboard.IsKeyPressed(Keys.Up)) key = MonoKeys.Up;
        else if (keyboard.IsKeyPressed(Keys.Down)) key = MonoKeys.Down;
        else if (keyboard.IsKeyPressed(Keys.Left)) key = MonoKeys.Left;
        else if (keyboard.IsKeyPressed(Keys.Right)) key = MonoKeys.Right;
        else if (keyboard.IsKeyPressed(Keys.Z)) key = MonoKeys.Z;

        if (key == null)
            return base.ProcessKeyboard(keyboard);

        MovementHandler.HandleMovement(board, key.Value);
        if (board.AreAllGoalsFilled())
        {
            state = State.LevelComplete;
            stateTime = TimeSpan.Zero;
            Sounds.Play([(392, 110), (523, 110), (659, 110), (784, 260), (659, 120),
                (698, 110), (880, 110), (988, 110), (1047, 450)]);
        }

        Draw();
        return true;
    }

    private void StartNextLevel()
    {
        if (LevelBuilder.CurrentLevelIndex() >= LevelBuilder.LevelCount())
        {
            state = State.GameComplete;
            stateTime = TimeSpan.Zero;
            Sounds.Play([(392, 110), (523, 110), (659, 110), (784, 280), (659, 110),
                (784, 280), (880, 110), (784, 110), (698, 110), (659, 110), (587, 110),
                (659, 110), (698, 110), (784, 200), (880, 130), (988, 130), (1047, 550)]);
            Draw();
            return;
        }

        board = LevelBuilder.BuildLevel();
        state = State.LevelIntro;
        stateTime = TimeSpan.Zero;
        Sounds.Play([(523, 55), (659, 55), (784, 55), (1047, 95)]);
        Draw();
    }

    private void RestartLevel()
    {
        if (board == null)
            return;

        LevelBuilder.SetCurrentLevel(LevelBuilder.CurrentLevelIndex() - 1);
        StartNextLevel();
    }

    private void Draw()
    {
        Surface.IsDirty = true;
        for (int y = 0; y < ScreenHeight; y++)
            for (int x = 0; x < ScreenWidth; x++)
            {
                var cell = Surface[x, y];
                cell.Glyph = 0;
                cell.Foreground = Color.Lime;
                cell.Background = Color.Black;
            }

        if (state == State.Menu)
        {
            Write(2, 2, "Welcome to Sisyphus!");
            Write(2, 4, "Press s at any time to skip to the next level.");
            Write(2, 5, "Press z to undo.");
            Write(2, 6, "Press r to restart the current level.");
            Write(2, 7, "Press q to quit the game.");
            Write(2, 9, "Press any key to start the game...");
            return;
        }

        if (state == State.GameComplete)
        {
            Write(2, 2, "Congratulations! You have won the game!");
            return;
        }

        if (board == null)
            return;

        Write(2, 1, $"Level {LevelBuilder.CurrentLevelIndex()} of {LevelBuilder.LevelCount()}");
        if (state != State.LevelIntro)
        {
            board.Render(Surface, (ScreenWidth - board.Cols) / 2, 5);
            Write(2, 18, "Arrow keys: move   Z: undo   R: restart");
            Write(2, 19, "S: skip level      Q: quit");
        }

        if (state == State.LevelComplete)
        {
            Write(2, 21, "You win! Well done, level completed!");
        }
    }

    private void Write(int x, int y, string text)
    {
        for (int i = 0; i < text.Length; i++)
            Surface[x + i, y].GlyphCharacter = text[i];
    }
}
