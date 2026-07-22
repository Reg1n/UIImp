using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Project1.Behavoir;
using System;
namespace Project1
{
    public class Handler : UIElement
    {
        public Application app;
        public GraphicsDevice gd;

        public UIElement focusedItem;
        public ContextMenu contextMenu;
        public Rectangle stretchSize;

        
        public UIWindow activeWindow;
        
        public Handler(Application app, GraphicsDevice gd) : base(null)
        {
            this.app = app;
            this.gd = gd;
            {
                UIWindow window = new TestWindow(this);
                CreateWindow(Point.Zero, window);
            }

            {
                UIWindow window = new TestWindow2(this);
                CreateWindow(new Point(100,2), window);
            }
            {
                UIWindow window = new TestWindow(this);
                CreateWindow(new Point(150, 200), window);
            }
        }
        public void CreateWindow(Point position, UIWindow window)
        {
            window.position = position;
            AddChild(window);
        }
        public void Update(float deltaTime)
        {
            if (contextMenu != null)
            {
                contextMenu.Update(deltaTime);
            }
            if (childs.Count >= 0)
            {
                for (int i = childs.Count - 1; i >= 0; i--)
                {
                    UIElement uIElement = childs[i];

                    if (new Rectangle(uIElement.position, uIElement.size).Contains(Input.MousePosition())
                        )
                    {
                        Input.mouseTargeted = uIElement;
                        break;
                    }
                }
                if (contextMenu != null && new Rectangle(contextMenu.position, contextMenu.size).Contains(Input.MousePosition()))
                {
                    Input.mouseTargeted = contextMenu;
                }
            }
            for (int i = childs.Count - 1; i >= 0; i--)
            {
                UIElement uIElement = childs[i];
                uIElement.Update(deltaTime);
            }

            if(Input.MouseButtonDown(0) && Input.mouseTargeted == null) 
            {
                activeWindow = null;
            }            
          
        }
        public void OpenContextMenu(ContextMenu contextMenu)
        {
            if (contextMenu == this.contextMenu)
            {
                this.contextMenu.Close();
                this.contextMenu = null;
                return;
            }
            else 
            {
                if (this.contextMenu != null)
                {
                    this.contextMenu.Close();
                }
                this.contextMenu = contextMenu;
                this.contextMenu.position = Input.MousePosition();
                this.contextMenu.Open();

            }           
        }
        public void OpenWindow(UIWindow window)
        {
            AddChild(window);
        }
        
        public void Draw(float deltaTime)
        {
            app._spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            app._spriteBatch.End();

            stretchSize = new Rectangle(0,0,app.WindowSize.X,app.WindowSize.Y);

            for (int i = 0; i < childs.Count; i++)
            {
                UIElement uIElement = childs[i];
                uIElement.Draw(deltaTime);
            }
            if (contextMenu != null)
            {
                contextMenu.Draw(deltaTime);
            }
        }
        public void Close()
        {
           // scene.Save();
        }
    }
}
