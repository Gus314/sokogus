using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SokoGus.Entities;
using SokoGus.Levels;
using SokoGus.Utilities;

namespace SokoGus
{
    public class Game1 : Microsoft.Xna.Framework.Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch spriteBatch;

        private Texture2D floorTexture;
        private Board board;
        public Game1()
        {

            _graphics = new GraphicsDeviceManager(this);
            _graphics.HardwareModeSwitch = false;
            board = LevelBuilder.BuildLevel();
        }

        protected override void Initialize()
        {
            _graphics.PreferredBackBufferWidth = 1920;
            _graphics.PreferredBackBufferHeight = 1080;
            _graphics.IsFullScreen = true;
            _graphics.ApplyChanges();

            spriteBatch = new SpriteBatch(_graphics.GraphicsDevice);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            floorTexture = Texture2D.FromStream(spriteBatch.GraphicsDevice, File.OpenRead("./graphics/entities/floor.png"));
        }

        private double lastCheck = 0;
        private bool hasWon = false;

        protected override void Update(GameTime gameTime)
        {
            if (gameTime.TotalGameTime.TotalMilliseconds - lastCheck < 100)
                return;

            lastCheck = gameTime.TotalGameTime.TotalMilliseconds;
            var key = Keyboard.GetState().GetPressedKeys().FirstOrDefault();

            MovementHandler.HandleMovement(board, key);
            if (board.AreAllGoalsFilled())
            {
                hasWon = true;
            }
            base.Update(gameTime);
        }

        private Dictionary<Type, Texture2D> textures = new Dictionary<Type, Texture2D>();

        private Texture2D GetTexture(Entity entity)
        {
            if (!textures.ContainsKey(entity.GetType()))
            {
                string path = $"./graphics/entities/{entity.GetType().Name.ToLower()}.png";
                textures[entity.GetType()] = Texture2D.FromStream(spriteBatch.GraphicsDevice, File.OpenRead(path));
            }
            return textures[entity.GetType()];
        }

        const int TileSize = 64;

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            spriteBatch.Begin(SpriteSortMode.FrontToBack, BlendState.AlphaBlend);
            if (hasWon)
            {
                string path = $"./graphics/victory.png";
                var texture = Texture2D.FromStream(spriteBatch.GraphicsDevice, File.OpenRead(path));
                spriteBatch.Draw(texture, new Rectangle(0, 0, 1920, 1080), Color.White);
            }
            else
            {
                for (int y = 0; y < board.Rows; y++)
                {
                    for (int x = 0; x < board.Cols; x++)
                    {
                        var entities = board.GetEntitiesAt(y, x);
                        var rectangle = new Rectangle(x * TileSize, y * TileSize, TileSize, TileSize);
                        var maskColor = Color.White;
                        spriteBatch.Draw(floorTexture, rectangle, null, maskColor, 0f, Vector2.Zero, SpriteEffects.None, 0f);

                        foreach (var next in entities)
                        {
                            var layerDepth = 0f;
                            var texture = GetTexture(next);
                            layerDepth = (next is Boulder || next is Player) ? 1.0f : 0.5f;

                            var rotation = 0f;
                            if (next is Conveyor conveyor)
                            {
                                switch (conveyor.Facing)
                                {
                                    case Direction.Up:
                                        rotation = 0f;
                                        break;
                                    case Direction.Right:
                                        rotation = MathHelper.PiOver2;
                                        break;
                                    case Direction.Down:
                                        rotation = MathHelper.Pi;
                                        break;
                                    case Direction.Left:
                                        rotation = -MathHelper.PiOver2;
                                        break;
                                }
                            }
                            var origin = new Vector2(texture.Width / 2f, texture.Height / 2f);
                            spriteBatch.Draw(texture, rectangle, null, maskColor, rotation, origin, SpriteEffects.None, layerDepth);
                        }
                    }
                }
            }
            spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}