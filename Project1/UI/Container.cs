using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace Project1
{
    public class ScrollBar : UIElement
    {
        Container container;
        const int width = 25;

        int scrollerPos;
        int scrollerLen = 50;

        Point scrollerPoint => position + new Point(0, scrollerPos);
        Point scrollerSize => new Point(width, scrollerLen);
      
        bool scrollerHover => Input.mouseTargeted == this && new Rectangle(scrollerPoint, scrollerSize).Contains(Input.MousePosition());

        public ScrollBar(Handler handler, Container container) : base(handler)
        {
            this.container = container;
        }
        Point mouseClickPos;
        float oldOffset;
        bool scrolling = false;
        public override void Update(float deltaTime)
        {
            base.Update(deltaTime);

            size = new Point(width, container.size.Y);
            position = container.position + new Point(container.size.X - width, 0);

            if (container.fieldSize.Y > container.size.Y)
            {
                scrollerLen = (int)(container.size.Y / (float)container.fieldSize.Y * this.size.Y);

                scrollerPos = (int)(container.offset.Y / (float)container.maxScroll * (size.Y - scrollerLen));

                if (scrollerHover)
                {
                    if (Input.MouseButtonDown(0))
                    {
                        mouseClickPos = Input.MousePosition();
                        oldOffset = container.offset.Y;
                        scrolling = true;
                    }
                   
                }
                if (scrolling)
                {
                    float dy = Input.MousePosition().Y - mouseClickPos.Y;

                    dy /= (size.Y - scrollerLen);
                    dy *= container.maxScroll;
                    container.offset.Y = oldOffset + dy;
                }

                if (Input.MouseButtonUp(0))
                {
                    scrolling = false;
                }
            }
        }

        public override void Draw(float deltaTime)
        {
            Graphic.DrawRectangle(position, size,new Color(100, 100, 100), Color.Black);



            Color c = Color.Black;

            if (scrollerHover || scrolling) c = new Color(40,40,40);
            if (container.fieldSize.Y > container.size.Y)
                Graphic.DrawRectangle(scrollerPoint, scrollerSize, Color.White, c);

            base.Draw(deltaTime);
        }
    }

    public class Container : UIElement
    {
        public Point fieldSize;
        public Vector2 offset = new Vector2(0, 0);
        protected int mouseScroll = 0;
        public int scrollbarWidth = pixelSize * 6;
       // public ScrollBar verticalScrollBar;
      //  public ScrollBar horizontalScrollBar = null;

        public bool offsetClamping = true;
       
        public Container(Handler handler, Point fieldSize) : base(handler)
        {
            //this.parent = parent;
            this.fieldSize = fieldSize;
            onHover += Container_onHover;
            onExit += Container_onExit;

            ScrollBar scroll = new ScrollBar(handler, this);
            AddChild(scroll);
            //verticalScrollBar = new ScrollBar(handler,this, ScrollBarType.Vertical);

        //    AddChild(verticalScrollBar);
           // offset.Y = 0;
        }

        private void Container_onExit()
        {

            bool realExit = !new Rectangle(position, size).Contains(Mouse.GetState().Position.X, Mouse.GetState().Position.Y);
            if (realExit && Input.mouseTargeted != null && Input.mouseTargeted.ChildOf(this))
            {
                //Console.WriteLine("AAAAAAAAAAAAAAAAAAAAA");

                Input.mouseTargeted = null;
            }
        }

        public void AddHorizontalSlider()
        {
           // horizontalScrollBar = new ScrollBar(handler, this, ScrollBarType.Horizontal);
            ////parent.childs.Add(horizontalScrollBar);
            //horizontalScrollBar.parent = parent;
        }
        protected virtual void Container_onHover()
        {
           
           
        }
        public int maxScroll => fieldSize.Y - size.Y;
        private void Scrolling()
        {
            float delta = Mouse.GetState().ScrollWheelValue - mouseScroll;
            offset.Y += delta * 0.5f;

            
        }
        public override void Update(float deltaTime)
        {
            base.Update(deltaTime);

            if (Input.mouseTargeted == this || ( Input.mouseTargeted != null && Input.mouseTargeted.ChildOf(this)))
            {
                Scrolling();
            }
            if (offsetClamping)
            {
                offset.Y = MathF.Min(maxScroll, offset.Y);
                offset.Y = MathF.Max(0, offset.Y);
                offset.X = MathF.Max(0, offset.X);
            }
            mouseScroll = Mouse.GetState().ScrollWheelValue;

            // UpdateChilds(deltaTime);


            /*if (offsetClamping && verticalScrollBar != null)
            {
                verticalScrollBar.Update(deltaTime);
            }
            if (verticalScrollBar != null)
            {
                verticalScrollBar.position = new Point(position.X + size.X - scrollbarWidth, position.Y);
                verticalScrollBar.size = new Point(scrollbarWidth, size.Y);
            }
            if (horizontalScrollBar != null)
            {
                horizontalScrollBar.position = new Point(position.X, position.Y + size.Y - scrollbarWidth);
                horizontalScrollBar.size = new Point(size.X, scrollbarWidth);
            }*/

            if (IsChild(Input.mouseTargeted))
            {
                Container_onHover();
            }
            
        }

        public override void Draw(float deltaTime)
        {
           
            base.Draw(deltaTime);
            
            Graphic.DrawRectangle(position, size, Color.White, Color.Black, 1);
            if (offsetClamping)
            {
               // verticalScrollBar.Draw(deltaTime);
            }

        }
        public virtual void DrawInContainer(float deltaTime)
        {

        }
      
        public override void FreeDraw(float deltaTime)
        {
            var sp = Graphic.spriteBatch;

            var graph = Graphic.application.GraphicsDevice;

            sp.Begin(rasterizerState: RasterizerState.CullNone,samplerState: SamplerState.PointClamp, transformMatrix: Matrix.CreateTranslation(-position.X, -position.Y, 0));

            graph.Viewport = new Viewport(position.X, position.Y, size.X, size.Y);

            DrawInContainer(deltaTime);

            DrawChilds(deltaTime);

            sp.End();

            graph.Viewport = new Viewport(0, 0, Graphic.application.WindowSize.X, Graphic.application.WindowSize.Y);

            base.FreeDraw(deltaTime);


        }
    }
}
