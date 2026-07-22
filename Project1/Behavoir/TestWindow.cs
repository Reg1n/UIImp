using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project1.Behavoir
{

    public class Fox : Container
    {
        Button button;
        Button button2;

        public Fox(Handler handler, Point fieldSize) : base(handler, fieldSize)
        {
            button = new Button(handler);
            AddChild(button);


            button2 = new Button(handler);
            AddChild(button2);
        }
        public override void Update(float deltaTime)
        {
            base.Update(deltaTime);

            button.size = new Point(200,30);
            button.position = this.position + new Point(0, fieldSize.Y - button.size.Y)-offset.ToPoint();

            button2.size = new Point(200, 100);
            button2.position = this.position + new Point(0, 220 - button.size.Y) - offset.ToPoint();
            UpdateChilds(deltaTime);
        }
    }
    internal class TestWindow : UIWindow
    {
        Fox container;
        public TestWindow(Handler handler) : base(handler)
        {
            minSize = new Vector2(400, 550);
            name = "Test";

            container = new Fox(handler, new Point(0, 0));
            AddChild(container);
        }

        public override void Update(float deltaTime)
        {
            base.Update(deltaTime);

            container.position = leftUpCorner;
            container.size = this.size - new Point(100, 50);
            container.fieldSize = new Point(300, 800);

            UpdateChilds(deltaTime);

        }
        public override void Draw(float deltaTime)
        {
            base.Draw(deltaTime);
        }
    }
}
