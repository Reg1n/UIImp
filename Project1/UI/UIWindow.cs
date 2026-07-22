using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Project1
{
    public class UIWindow : UIElement
    {
        public bool drag = false;
        Point mouseDragPos;
        Point oldPos;
        Point oldSize;

        Button buttnExit;
        Button buttonStretch;
        int padding1 = 5;
        protected int upEdge;
        public bool stretched = false;
        public bool closed;
        public Rectangle lastSize;
        public int stretchLine = 10;

        bool stretchRight = false;
        bool stretchBottom = false;
        bool stretchDrag => stretchRight || stretchBottom;
        public Vector2 minSize  =new Vector2(0,0);

        public Point leftUpCorner => this.position+new Point(0, upEdge);

        public UIWindow(Handler handler) : base(handler)
        {
            onClick += UIWindow_onClick;
            onKeyUp += UIWindow_onKeyUp;
            onHover += UIWindow_onHover;
            onExit += UIWindow_onExit;

            position = new Point(40, 40);
            size = new Point(220, 220);
            minSize = new Vector2(100,100);
            buttnExit = new Button(handler);
            buttnExit.onClick += Close;
            buttnExit.SetText("x");
            AddChild(buttnExit); 

            buttonStretch = new Button(handler);
            buttonStretch.onClick += Stretch;
            buttonStretch.SetText("-");
            AddChild(buttonStretch);
        }
        
      

        private void UIWindow_onHover()
        {
            if (drag) return;
            int x = Input.MousePosition().X;
            int y = Input.MousePosition().Y;
            
            stretchRight = false;
            stretchBottom = false;

            Mouse.SetCursor(MouseCursor.Arrow);
            if (x < position.X+size.X && x > position.X + size.X - stretchLine)
            {
                Mouse.SetCursor(MouseCursor.SizeWE);
                stretchRight = true;
            }

            if (y < position.Y + size.Y && y > position.Y + size.Y - stretchLine)
            {
                Mouse.SetCursor(MouseCursor.SizeNS);
                stretchBottom = true;
            }
            if(stretchBottom && stretchRight)
            {
                Mouse.SetCursor(MouseCursor.SizeNWSE);
            }
        }

        private void UIWindow_onExit()
        {
            Mouse.SetCursor(MouseCursor.Arrow);

        }
        public void Stretch()
        {
            stretched = !stretched;
            if(stretched == true)
            {
                lastSize = new Rectangle(position, size);
            }
            if(stretched== false)
            {
                position = lastSize.Location;
                size = lastSize.Size;
            }
        }

        private void UIWindow_onClick()
        {
           
        }
        private void Click()
        {
            if (Input.mouseTargeted != this) return;
            drag = true;
            mouseDragPos = Input.MousePosition();
            oldPos = position;
            oldSize = size;
            handler.childs.Remove(this);
            handler.childs.Add(this);
            handler.activeWindow = this;
        }
        private void UIWindow_onKeyUp()
        {
            
        }
        public void Close()
        {
            handler.childs.Remove(this);
            handler.childs.Insert(0, this);
            Input.mouseTargeted = null;
            closed = true;
        }
        public void Open()
        {
            handler.childs.Remove(this);
            handler.childs.Add(this);
            closed = false; 
        }
        public override void Update(float deltaTime)
        {
            //Console.WriteLine(drag);
            
            if (closed) return;
            if (drag)
            {
                Point direction = (Input.MousePosition() - mouseDragPos);
                Point changedSize = oldSize;
                if (stretchRight)
                {
                    changedSize += new Point(direction.X,0);
                }
                if (stretchBottom)
                {
                    changedSize += new Point(0, direction.Y);
                }
                size = changedSize;
                if(!stretchDrag)
                {                   
                    position = oldPos + direction;
                }
            }
            if (stretched)
            {
                position = handler.stretchSize.Location;
                size = handler.stretchSize.Size;
            }
            size.X = (int)MathF.Max(minSize.X, size.X);
            size.Y = (int)MathF.Max(minSize.Y, size.Y);

            base.Update(deltaTime);

            if (Input.mouseTargeted == this && Input.MouseButtonDown(0))
            {
                Click();
            }
            if (Input.mouseTargeted == this && Input.MouseButtonUp(0) && drag)
            {
                drag = false;
                if (!stretchBottom && !stretchRight)
                {
                    position = oldPos + (Input.MousePosition() - mouseDragPos);
                }
            }
            //UpdateChilds(deltaTime);
            buttnExit.size = new Point(30, 30);
            buttnExit.position = position + new Point(size.X - buttnExit.size.X - padding1, padding1);

            buttonStretch.size = new Point(30, 30);
            buttonStretch.position = new Point(buttnExit.position.X - buttonStretch.size.X - padding1, position.Y + padding1);
            
           
        }

        public override void Draw(float deltaTime)
        {
            if (closed) return;



            Graphic.spriteBatch.Begin(samplerState: SamplerState.PointClamp, blendState: BlendState.AlphaBlend);
            
                Graphic.DrawRectangle(position, size, Color.White, Color.Black); 
                DrawInside(deltaTime);

            Graphic.spriteBatch.End();

            base.FreeDraw(deltaTime);

            base.Draw(deltaTime);
        }
        public virtual void DrawInside(float deltaTime)
        {
            Graphic.DrawText(name, position+new Point(padding1,padding1), Color.White);
            upEdge = padding1+buttnExit.size.Y;
            DrawChilds(deltaTime);

        }
      
    }
}
