using SadConsole;
using SadConsole.Input;
using SadRogue.Primitives;
using MonoKeys = Microsoft.Xna.Framework.Input.Keys;

namespace Sisyphus;

public sealed class BoardScreen : GameScreenSurface
{
    private enum State { Intro, Playing, Complete }

    private Board? board;
    private int levelNumber;
    private int levelCount;
    private State state;
    private TimeSpan stateTime;

    public event Action? Completed;

    public void Load(Board board, int levelNumber, int levelCount)
    {
        this.board = board;
        this.levelNumber = levelNumber;
        this.levelCount = levelCount;
        state = State.Intro;
        stateTime = TimeSpan.Zero;
        Sounds.Play([(523, 55), (659, 55), (784, 55), (1047, 95)]);
        Draw();
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);
        stateTime += delta;

        if (state == State.Intro && stateTime >= TimeSpan.FromSeconds(1))
        {
            state = State.Playing;
            Draw();
        }
        else if (state == State.Complete && stateTime >= TimeSpan.FromSeconds(3))
        {
            Completed?.Invoke();
        }
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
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
            state = State.Complete;
            stateTime = TimeSpan.Zero;
            Sounds.Play([(392, 110), (523, 110), (659, 110), (784, 260), (659, 120),
                (698, 110), (880, 110), (988, 110), (1047, 450)]);
        }

        Draw();
        return true;
    }

    private void Draw()
    {
        if (board != null)
            DrawTo(Surface, board, levelNumber, levelCount, state == State.Intro, state == State.Complete);
    }

    public static void DrawTo(ICellSurface surface, Board board, int levelNumber, int levelCount,
        bool intro, bool complete)
    {
        ClearSurface(surface);
        Write(surface, 2, 1, $"Level {levelNumber} of {levelCount}");
        if (!intro)
        {
            Render(surface, board, (surface.Width - board.Cols) / 2, 5);
            Write(surface, 2, 18, "Arrow keys: move   Z: undo   R: restart");
            Write(surface, 2, 19, "G: goto level      Q: quit");
        }

        if (complete)
            Write(surface, 2, 21, "You win! Well done, level completed!");
    }

    public static void Render(ICellSurface surface, Board board, int offsetX = 0, int offsetY = 0)
    {
        for (int row = 0; row < board.Rows; row++)
        {
            for (int col = 0; col < board.Cols; col++)
            {
                var topEntity = board.TopEntity(board.GetEntitiesAt(row, col));
                var cell = surface[offsetX + col, offsetY + row];
                cell.GlyphCharacter = topEntity?.Representation ?? '.';
                cell.Foreground = topEntity?.Color ?? new Color(45, 45, 45);
                cell.Background = Color.Black;
            }
        }
        surface.IsDirty = true;
    }
}
