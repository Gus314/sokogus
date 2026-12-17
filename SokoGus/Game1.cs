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
            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 600;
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
        protected override void Update(GameTime gameTime)
        {
            if (gameTime.TotalGameTime.TotalMilliseconds - lastCheck < 100)
                return;

            lastCheck = gameTime.TotalGameTime.TotalMilliseconds;
            var key = Keyboard.GetState().GetPressedKeys().FirstOrDefault();

            MovementHandler.HandleMovement(board, key);
            if (board.AreAllGoalsFilled())
            {
                spriteBatch.DrawString(Content.Load<SpriteFont>("DefaultFont"), "You win!", new Vector2(100, 100), Color.White);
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

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            spriteBatch.Begin();
            for (int y = 0; y < board.Rows; y++)
            {
                for (int x = 0; x < board.Cols; x++)
                {

                    var first = board.GetEntitiesAt(y, x).FirstOrDefault();
                    var texture = first != null ? GetTexture(first) : floorTexture;
                    spriteBatch.Draw(texture, new Rectangle(x * 32, y * 32, 32, 32), Color.White);
                }
            }
            spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}