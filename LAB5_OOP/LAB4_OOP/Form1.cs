using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB4_OOP
{
    public partial class Form1 : Form
    {
        private readonly CanvasForBomber _canvas;
        private DirectionType _checkBordersState = DirectionType.None;
        public Form1()
        {
            InitializeComponent();
            _canvas = new CanvasForBomber();
            _canvas.SetPictureSize(pictureBoxBomber.Width, pictureBoxBomber.Height);
        }

        private void Draw() => pictureBoxBomber.Image = _canvas.DrawCanvas();

        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            Random rnd = new();
            DrawingBomber bomber = new();

            EngineCount[] engines = { EngineCount.Two, EngineCount.Four, EngineCount.Six };
            EngineCount randomEngine = engines[rnd.Next(engines.Length)];

            bomber.Init(
                speed: rnd.Next(100, 300),
                weight: rnd.Next(1000, 3000),
                bodyColor: Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256)),
                engines: randomEngine
            );

            if (_canvas.InsertBomber(bomber))
            {
                _canvas.SetBomberPosition(rnd.Next(10, 100), rnd.Next(10, 100));
                Draw();
            }
        }

        private void ButtonMove_Click(object sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            DirectionType direction = btn.Name switch
            {
                "buttonUp" => DirectionType.Up,
                "buttonDown" => DirectionType.Down,
                "buttonLeft" => DirectionType.Left,
                "buttonRight" => DirectionType.Right,
                _ => DirectionType.None
            };

            if (_canvas.MoveBomber(direction))
                Draw();
        }

        private void ButtonCheckBorders_Click(object sender, EventArgs e)
        {
            Random rnd = new();
            switch (_checkBordersState)
            {
                case DirectionType.None:
                case DirectionType.Down:
                    _canvas.SetBomberPosition(-100, rnd.Next(10, 100));
                    _checkBordersState = DirectionType.Left;
                    break;
                case DirectionType.Left:
                    _canvas.SetBomberPosition(rnd.Next(10, 100), -100);
                    _checkBordersState = DirectionType.Up;
                    break;
                case DirectionType.Up:
                    _canvas.SetBomberPosition(pictureBoxBomber.Width + 100, rnd.Next(10, 100));
                    _checkBordersState = DirectionType.Right;
                    break;
                case DirectionType.Right:
                    _canvas.SetBomberPosition(rnd.Next(10, 100), pictureBoxBomber.Height + 100);
                    _checkBordersState = DirectionType.Down;
                    break;
            }
            Draw();
        }
    }

}
