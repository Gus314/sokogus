using SadConsole;
using SadConsole.Input;
using Sisyphus.Levels;
using Sisyphus.Scenes;

namespace Sisyphus;

public sealed class GameScreen : GameScreenSurface
{
    public const int ScreenWidth = 64;
    public const int ScreenHeight = 24;

    private enum State { Menu, Board, Scene, GotoLevel, GameComplete }

    private readonly MenuScreen menuScreen = new();
    private readonly BoardScreen boardScreen = new();
    private readonly SceneScreen sceneScreen = new();
    private readonly GotoLevelScreen gotoLevelScreen = new();
    private State state = State.Menu;
    private TimeSpan stateTime;

    public GameScreen()
    {
        UseKeyboard = true;
        Children.Add(menuScreen);
        Children.Add(boardScreen);
        Children.Add(sceneScreen);
        Children.Add(gotoLevelScreen);
        Show(menuScreen);

        menuScreen.StartRequested += StartNextLevel;
        boardScreen.Completed += FinishCurrentLevel;
        sceneScreen.ContinueRequested += StartNextLevel;
        gotoLevelScreen.ContinueRequested += StartNextLevel;

        LevelBuilder.SetCurrentLevel(0);
        SceneBuilder.SetCurrentScene(0);

        if (LevelBuilder.LevelCount() != SceneBuilder.SceneCount())
            throw new InvalidOperationException("The number of levels must match the number of scenes.");

        Sounds.Initialize();
        Sounds.Play([(523, 100), (659, 100), (784, 100), (659, 100), (698, 100),
            (880, 100), (784, 180), (659, 90), (784, 90), (1047, 320)]);
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);

        if (state == State.GameComplete)
        {
            stateTime += delta;
            if (stateTime >= TimeSpan.FromSeconds(3))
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

        if (keyboard.IsKeyPressed(Keys.G))
        {
            GotoLevel();
            return true;
        }
        if (keyboard.IsKeyPressed(Keys.R) && state == State.Board)
        {
            RestartLevel();
            return true;
        }

        return state switch
        {
            State.Menu => menuScreen.ProcessKeyboard(keyboard),
            State.Board => boardScreen.ProcessKeyboard(keyboard),
            State.Scene => sceneScreen.ProcessKeyboard(keyboard),
            State.GotoLevel => gotoLevelScreen.ProcessKeyboard(keyboard),
            _ => base.ProcessKeyboard(keyboard)
        };
    }

    private void GotoLevel()
    {
        gotoLevelScreen.Load(LevelBuilder.CurrentLevelIndex());
        state = State.GotoLevel;
        Show(gotoLevelScreen);
    }

    private void StartNextLevel()
    {
        // Note that this is not on FinishCurrentLevel to ensure the final scenes is displayed.
        if (LevelBuilder.CurrentLevelIndex() >= LevelBuilder.LevelCount())
        {
            FinishGame();
            return;
        }

        boardScreen.Load(LevelBuilder.BuildLevel(), LevelBuilder.CurrentLevelIndex(), LevelBuilder.LevelCount());
        state = State.Board;
        Show(boardScreen);
    }

    private void FinishCurrentLevel()
    {
        sceneScreen.Load(SceneBuilder.BuildScene(), SceneBuilder.CurrentSceneIndex(), SceneBuilder.SceneCount());
        state = State.Scene;
        Show(sceneScreen);
    }

    private void FinishGame()
    {
        state = State.GameComplete;
        stateTime = TimeSpan.Zero;
        Sounds.Play([(392, 110), (523, 110), (659, 110), (784, 280), (659, 110),
            (784, 280), (880, 110), (784, 110), (698, 110), (659, 110), (587, 110),
            (659, 110), (698, 110), (784, 200), (880, 130), (988, 130), (1047, 550)]);
        Show(null);
        Write(2, 2, "Congratulations! You have won the game!");
    }

    private void RestartLevel()
    {
        LevelBuilder.SetCurrentLevel(LevelBuilder.CurrentLevelIndex() - 1);
        StartNextLevel();
    }

    private void Show(GameScreenSurface? screen)
    {
        menuScreen.IsVisible = menuScreen.IsEnabled = screen == menuScreen;
        boardScreen.IsVisible = boardScreen.IsEnabled = screen == boardScreen;
        sceneScreen.IsVisible = sceneScreen.IsEnabled = screen == sceneScreen;
        gotoLevelScreen.IsVisible = gotoLevelScreen.IsEnabled = screen == gotoLevelScreen;
        ClearSurface();
    }
}
