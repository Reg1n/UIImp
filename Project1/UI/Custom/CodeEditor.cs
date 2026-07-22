using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text;
using TextCopy;
namespace Project1
{
    public class TextField : Container
    {
        private string _text;
        public string text
        {
            set { 
                if(backSaves.Count >= backSavesCount)
                {
                    backSaves.RemoveAt(0);
                }
                if (_text != null)
                {
                    backSaves.Add(_text);
                }
                _text = value;
               // if ((parent is CodeEditor) && (parent as CodeEditor).onTextChanged != null)
                {
                //    (parent as CodeEditor).onTextChanged.Invoke();
                }
                if (onTextChanged != null)
                {
                    onTextChanged.Invoke();
                }
            }
            get { return _text; }
        }
        public EventHandler onTextChanged;

        int cursorPosition = 0;
        bool focused = false;
        public Point symbolSize;
        int _linesCount;
        public int linesCount => _linesCount;

        int line = 0;
        int maxline = 0;
        int maxCursorPos;
        Point selectedField;
        bool oneLine = false;
        const int backSavesCount = 50;
        public List<string> backSaves = new List<string>(backSavesCount);
        public TextField(Handler handler, Point fieldSize, bool oneLine = false) : base(handler, fieldSize)
        {
            this.oneLine = oneLine;
            text = "";
            onClick += TextEditor_onClick;
            onHover += TextEditor_onHover;
            onTextChanged += ReToken;
            symbolSize = Fonts.monospace.MeasureString("a").ToPoint();
        }   
        public void ReToken()
        {

        }

        private void TextEditor_onHover()
        {
            if (Input.MouseButtonDown(0))
            {
                Point pos = Input.MousePosition() - position + offset.ToPoint();
                Point symbolPos = new Point((int)MathF.Round(pos.X / (float)symbolSize.X), pos.Y / symbolSize.Y);
                SetCursor(symbolPos.Y, symbolPos.X);
                //selectedField = new Point(0, 0);

                selectedField.X = cursorPosition;
                selectedField.Y = cursorPosition;

            }
            if (Input.MouseButtonPress(0))
            {
                Point pos = Input.MousePosition() - position + offset.ToPoint();
                Point symbolPos = new Point((int)MathF.Round(pos.X / (float)symbolSize.X), pos.Y /symbolSize.Y);
                SetCursor(symbolPos.Y, symbolPos.X);
                selectedField.Y = cursorPosition;
            }
        }

        private void TextEditor_onClick()
        {
            if (handler.focusedItem == null && hovering)
            {
                handler.app.Window.TextInput -= Window_TextInput;
                handler.app.Window.TextInput += Window_TextInput;
                focused = true;
                handler.activeWindow = parent as UIWindow;              
            }            
        }
        public override void DrawInContainer(float deltaTime)
        {
            base.DrawInContainer(deltaTime);
            Point symbolPos = new Point();
            int tokenIndex = 0;
            line = 0;
            _linesCount = 1;
            for (int i = 0; i < text.Length; i++)
            {
              //  if (tokens != null && tokens.Count != 0 && tokenIndex != tokens.Count - 1 && i >= tokens[tokenIndex + 1].pos) tokenIndex += 1;
                Point drawPos = new Point(symbolPos.X * symbolSize.X, symbolPos.Y * symbolSize.Y);
                if (text[i] == 13)
                {
                    symbolPos.Y += 1;
                    symbolPos.X = 0;
                    if (i < cursorPosition)
                    {
                        line = 0;
                    }
                    _linesCount += 1;
                }
                Point pos = position + drawPos - offset.ToPoint();
                if (i == cursorPosition)
                {
                    Graphic.DrawLine(pos, pos + new Point(0, symbolSize.Y), new Color(100, 100, 100), 3);
                }
                else if (i == cursorPosition-1 && cursorPosition == text.Length)
                {
                   // Console.WriteLine(cursorPosition + "-" + text.Length + "-" + symbolPos);
                    if(text[i] == 13)
                    {
                        pos = position + new Point(symbolPos.X * symbolSize.X, symbolPos.Y * symbolSize.Y);
                    }
                    else
                    {
                        pos += new Point(symbolSize.X, 0);
                    }
                    Graphic.DrawLine(pos, pos + new Point(0, symbolSize.Y), new Color(100, 100, 100), 3);
                }

                if ((i >= selectedField.X && i < selectedField.Y) ||
                   (i >= selectedField.Y && i < selectedField.X))
                {
                    Point p = position + drawPos - offset.ToPoint();
                    Graphic.DrawRectangle(p, symbolSize, new Color(30, 30, 30), new Color(30, 30, 30));
                }
                if (text[i] != 13)
                {
                    //TokenColor tc = new TokenColor(255, 255, 255);
                   // if (tokens != null)
                    {
                      //  tc = tokens[tokenIndex].color;
                    }
                    Graphic.DrawText(text[i].ToString(), position + drawPos - offset.ToPoint(), new Color(255, 255, 255), Fonts.monospace);
                    if (i < cursorPosition)
                    {
                        line += 1;
                    }
                    symbolPos.X += 1;
                }
               
            }
            if (maxline == -1) maxline = line;
        }
        public override void Update(float deltaTime)
        {
            base.Update(deltaTime);
            {
                if (Input.KeyDown(Keys.Right))
                {
                    cursorPosition += 1;
                    maxline = -1;
                    selectedField = new Point(0, 0);

                }
                if (Input.KeyDown(Keys.Left))
                {
                    cursorPosition -= 1;
                    maxline = -1;
                    selectedField = new Point(0, 0);
                }

                if (Input.KeyDown(Keys.Up))
                {
                    cursorPosition -= line + 1;

                    while (cursorPosition > 0 && text[cursorPosition - 1] != 13)
                        cursorPosition--;
                    for (int i = 0; i < maxline && cursorPosition >= 0 && cursorPosition + 1 < text.Length && text[cursorPosition] != 13; i++)
                        cursorPosition += 1;
                    selectedField = new Point(0, 0);
                }

                if (Input.KeyDown(Keys.Down))
                {
                    do
                        cursorPosition++;
                    while (cursorPosition < text.Length && text[cursorPosition - 1] != 13);
                    for (int i = 0; i < maxline && cursorPosition >= 0 && cursorPosition + 1 < text.Length && text[cursorPosition] != 13; i++)
                        cursorPosition += 1;
                    selectedField = new Point(0, 0);

                }
            }
            cursorPosition = Math.Min(cursorPosition, text.Length);
            cursorPosition = Math.Max(cursorPosition, 0);

            fieldSize = new Point(0, linesCount*symbolSize.Y);
            UpdateChilds(deltaTime);
            if (focused)
            {
                if (Input.KeyPressed(Keys.LeftControl))
                {
                    Clipboard clipboard = new Clipboard();
                    if (Input.KeyDown(Keys.V))
                    {
                        string text = clipboard.GetText();
                        text = text.Replace("\n", "");
                        if (oneLine)
                            text = text.Replace("\r", "");
                        this.text = this.text.Insert(cursorPosition, text);
                        cursorPosition += text.Length;
                        Console.WriteLine(text);
                    }
                    if (Input.KeyDown(Keys.C))
                    {
                        int start = Math.Min(selectedField.X, selectedField.Y);
                        int end = Math.Max(selectedField.X, selectedField.Y);

                        text.Remove(start, end - start);

                        string fragment = "";
                        for(int i =0;i< end - start; i++)
                        {
                            fragment += text[start + i];
                        }
                        clipboard.SetText(fragment);
                    }
                   if (Input.KeyDown(Keys.Z) && backSaves.Count > 0)
                    {
                        _text = backSaves[backSaves.Count - 1];

                        backSaves.RemoveAt(backSaves.Count - 1);

                        onTextChanged.Invoke();
                    }
                }
            }

        }
        public void SetCursor(int line, int row)
        {
            if (text == "") return;
            int l = 0;
            cursorPosition = 0;
            for(int i = 0; i < text.Length; i++)
            {
                if (l == line)
                {
                    cursorPosition = i;
                    for (int j = 0; j < row && cursorPosition < text.Length && text[cursorPosition] != 13;j++)
                    {
                        cursorPosition +=1;
                    }
                    return;
                }
                if (text[i] == 13) l++;
               
            }
            cursorPosition = text.Length;



        }
        
        private void Window_TextInput(object sender, TextInputEventArgs e)
        {
            if (handler.activeWindow != parent) return; 

            int cursorPos = cursorPosition;
            if (selectedField != new Point(0, 0))
            {
                int start = Math.Min(selectedField.X, selectedField.Y);
                int end = Math.Max(selectedField.X, selectedField.Y);

                text = text.Remove(start, end - start);
                cursorPosition = start;              
                selectedField = new Point(0, 0);
                if (e.Key == Keys.Delete || e.Key == Keys.Back)
                {
                    onTextChanged.Invoke();
                    return;
                }
            }
            if (e.Key == Keys.Tab)
            {
                text = text.Insert(cursorPosition, "    ");
                cursorPosition += 4;
                onTextChanged.Invoke();
                return;
            }
            if (e.Key == Keys.Escape)
            {
                focused = false;
                handler.app.Window.TextInput -= Window_TextInput;
                onTextChanged.Invoke();
                return;
            }
            if (e.Key == Keys.Back)
            {
                if (text.Length > 0 && cursorPosition != 0)
                {
                    text = text.Remove(cursorPosition - 1, 1);
                    cursorPosition -= 1;
                }
                onTextChanged.Invoke();
                return;
            }
            if (e.Key == Keys.Delete)
            {
                if (text.Length > 0 && text.Length > cursorPosition)
                {
                    text = text.Remove(cursorPosition, 1);                
                }
                onTextChanged.Invoke();
                return;
            }        
            if(e.Key == Keys.Enter && oneLine)
            {
                focused = false;
                handler.app.Window.TextInput -= Window_TextInput;
                onTextChanged.Invoke();
                return;
            }
            text = text.Insert(cursorPosition, e.Character.ToString());
            cursorPosition += 1;
            if (cursorPos != cursorPosition)
            {
                maxline = -1;
            }
            onTextChanged.Invoke();
        }
    }

   /* public class CodeEditor : UIWindow
    {
        public TextField container;
        int padding = 15;
        int padding2 = 30;
        Button build;
        File file;
        public CodeEditor(Handler handler, File file) : base(handler)
        {
            this.file = file;
            container = new TextField(handler, this, new Point(100, 100));
            AddChild(container);
            container.onTextChanged += TextChanged;
            container.onTextChanged += container.ReToken;

            name = "Script";

            build = new Button(handler);
            build.SetText("Build");
            build.onClick += Build_onClick;
            AddChild(build);
        }

        private void TextChanged()
        {
           // throw new NotImplementedException();
        }

        private void Build_onClick()
        {
            file.Build();
            //XLang.Build(container.text, new Library[] { new MainLib()});

        }

        public override void Update(float deltaTime)
        {
            base.Update(deltaTime);
            build.size = new Point(150, 30);
            build.position = position + new Point(0, upEdge) + new Point(padding);
            container.fieldSize = new Point(container.size.X,container.linesCount*container.symbolSize.Y);
        }
        public override void DrawInside(float deltaTime)
        {
            container.size = size-new Point(padding*2)-new Point(container.scrollbarWidth, padding2 + upEdge);
            container.position = position + new Point(padding) + new Point(0, upEdge + padding2);
            base.DrawInside(deltaTime);
        }
    }*/
}