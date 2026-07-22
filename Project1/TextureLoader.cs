using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Project1
{
    public static class Textures
    {
        public static Texture2D file;
        public static Texture2D core;
        public static Texture2D box;

    }
    public static class Fonts
    {
        public static SpriteFont defaultFont;
        public static SpriteFont monospace;
    }
    public static class TextureLoader
    {
        public static readonly List<Texture2D> textures = new List<Texture2D>();
        public static readonly List<SpriteFont> fonts = new List<SpriteFont>();

        
        public static Texture2D AddTexture(ContentManager content,string path)
        {
            Texture2D texture = content.Load<Texture2D>(path);
            textures.Add(texture);
            return texture;
        }
        public static SpriteFont AddFont(ContentManager content, string path)
        {
            SpriteFont font = content.Load<SpriteFont>(path);
            fonts.Add(font);
            return font;
        }
        public static void LoadFonts(ContentManager content)
        {
            Fonts.defaultFont = AddFont(content, "SchprotnyaFont");
            Fonts.monospace = AddFont(content, "monospace");

        }
        public static void LoadTextures(ContentManager content,GraphicsDevice graphicsDevice)
        {
           // Textures.file = AddTexture(content, "Textures/File");
          //  Textures.core = AddTexture(content, "Textures/core");
          //  Textures.box = AddTexture(content, "Textures/box");
        }
    }
}
