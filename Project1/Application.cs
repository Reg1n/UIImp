using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Project1
{
    public class Application : Game
    {
        private GraphicsDeviceManager _graphics;
        public SpriteBatch _spriteBatch;
        public Point WindowSize => Window.ClientBounds.Size;
        Handler handler;
        public Application()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            //Window.e


        }

        protected override void Initialize()
        {
            base.Initialize();
            Input.tf = this;
            Graphic.Init(this);
            Window.AllowUserResizing = true;
            int width = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            int height = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;

            _graphics.PreferredBackBufferWidth = 1080;
            _graphics.PreferredBackBufferHeight = 780;
            _graphics.ApplyChanges();

            handler = new Handler(this, GraphicsDevice);
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            TextureLoader.LoadFonts(Content);
            TextureLoader.LoadTextures(Content, GraphicsDevice);
        }

        protected override void Update(GameTime gameTime)
        {

            float time = gameTime.ElapsedGameTime.Milliseconds / 400f;


            handler.Update(time);
            Input.Update(time);

            base.Update(gameTime);
        }
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            float time = gameTime.ElapsedGameTime.Milliseconds / 400f;


            handler.Draw(time);


            base.Draw(gameTime);
        }
      //  protected override void OnExiting(object sender, EventArgs args)
        //{
      //      handler.Close();
      //      base.OnExiting(sender, args);
      //  }

    }
}
