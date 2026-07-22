using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project1.Behavoir
{
    public class TestWindow2 : UIWindow
    {
        TextField textEditor;
        int padding = 10;
        public TestWindow2(Handler handler) : base(handler)
        {
            name = "ww";
            textEditor = new TextField(handler,new Point(0,0));
            AddChild(textEditor);
        }
        public override void Update(float deltaTime)
        {
            base.Update(deltaTime);

            textEditor.size = this.size + this.position - leftUpCorner - new Point(padding) * 2;
            textEditor.position = leftUpCorner + new Point(padding);

            UpdateChilds(deltaTime);
        }
    }
}
