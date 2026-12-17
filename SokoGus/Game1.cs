using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SokoGus.Entities;
using SokoGus.Levels;

namespace SokoGus
{
    public class Game1 : Microsoft.Xna.Framework.Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch spriteBatch;

        private Board board;
        public Game1()
        {

            _graphics = new GraphicsDeviceManager(this);
            board = LevelBuilder.BuildLevel();
        }

        protected override void Initialize()
        {
            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 600;
            Window.Position = new Point(100, 100);
            _graphics.ApplyChanges();

            spriteBatch = new SpriteBatch(_graphics.GraphicsDevice);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            // TODO: use this.Content to load your game content here
        }

        private double lastCheck = 0;
        protected override void Update(GameTime gameTime)
        {
            if (gameTime.TotalGameTime.TotalMilliseconds - lastCheck < 100)
                return;

            lastCheck = gameTime.TotalGameTime.TotalMilliseconds;
            var key = Keyboard.GetState().GetPressedKeys().FirstOrDefault();

            MovementHandler.HandleMovement(board, key);
            if (board.AreAllGoalsFilled())
            {
                // TODO: Display win text visually
                System.Console.WriteLine("You win!");
                Exit();
            }
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            spriteBatch.Begin();
            for (int y = 0; y < board.Rows; y++)
                for (int x = 0; x < board.Cols; x++)
                {
                    var first = board.GetEntitiesAt(y, x).FirstOrDefault();
                    if (first != null)
                    {
                        if (first is Boulder)
                        {
                            Texture2D boulderTexture = Texture2D.FromStream(spriteBatch.GraphicsDevice, File.OpenRead("./graphics/entities/boulder.png"));
                            spriteBatch.Draw(boulderTexture, new Rectangle(x * 32, y * 32, 32, 32), Color.White);
                        }
                        else if (first is Conveyor)
                        {
                            Texture2D conveyorTexture = Texture2D.FromStream(spriteBatch.GraphicsDevice, File.OpenRead("./graphics/entities/conveyor.png"));
                            spriteBatch.Draw(conveyorTexture, new Rectangle(x * 32, y * 32, 32, 32), Color.White);
                        }
                        else if (first is Teleporter)
                        {
                            Texture2D teleporterTexture = Texture2D.FromStream(spriteBatch.GraphicsDevice, File.OpenRead("./graphics/entities/teleporter.png"));
                            spriteBatch.Draw(teleporterTexture, new Rectangle(x * 32, y * 32, 32, 32), Color.White);
                        }
                        else if (first is Player)
                        {
                            Texture2D playerTexture = Texture2D.FromStream(spriteBatch.GraphicsDevice, File.OpenRead("./graphics/entities/player.png"));
                            spriteBatch.Draw(playerTexture, new Rectangle(x * 32, y * 32, 32, 32), Color.White);
                        }
                        else if (first is Wall)
                        {
                            Texture2D wallTexture = Texture2D.FromStream(spriteBatch.GraphicsDevice, File.OpenRead("./graphics/entities/wall.png"));
                            spriteBatch.Draw(wallTexture, new Rectangle(x * 32, y * 32, 32, 32), Color.White);
                        }
                        else if (first is Goal)
                        {
                            Texture2D goalTexture = Texture2D.FromStream(spriteBatch.GraphicsDevice, File.OpenRead("./graphics/entities/goal.png"));
                            spriteBatch.Draw(goalTexture, new Rectangle(x * 32, y * 32, 32, 32), Color.White);
                        }
                        else if (first is Portal)
                        {
                            Texture2D portalTexture = Texture2D.FromStream(spriteBatch.GraphicsDevice, File.OpenRead("./graphics/entities/portal.png"));
                            spriteBatch.Draw(portalTexture, new Rectangle(x * 32, y * 32, 32, 32), Color.White);
                        }
                        else if (first is Destination)
                        {
                            Texture2D destinationTexture = Texture2D.FromStream(spriteBatch.GraphicsDevice, File.OpenRead("./graphics/entities/destination.png"));
                            spriteBatch.Draw(destinationTexture, new Rectangle(x * 32, y * 32, 32, 32), Color.White);
                        }
                        else if (first is Fire)
                        {
                            Texture2D fireTexture = Texture2D.FromStream(spriteBatch.GraphicsDevice, File.OpenRead("./graphics/entities/fire.png"));
                            spriteBatch.Draw(fireTexture, new Rectangle(x * 32, y * 32, 32, 32), Color.White);
                        }
                    }
                    else
                    {
                        Texture2D floorTexture = Texture2D.FromStream(spriteBatch.GraphicsDevice, File.OpenRead("./graphics/entities/floor.png"));
                        spriteBatch.Draw(floorTexture, new Rectangle(x * 32, y * 32, 32, 32), Color.White);
                    }
                }
            spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}