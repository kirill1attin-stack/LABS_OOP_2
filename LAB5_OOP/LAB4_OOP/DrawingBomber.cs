using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB4_OOP
{
    public class DrawingBomber
    {
        private EntityBomber? _entityBomber;
        private int? _startPosX;
        private int? _startPosY;

        private readonly int _drawingWidth = 120;
        private readonly int _drawingHeight = 60;

        public int? PosX => _startPosX;
        public int? PosY => _startPosY;
        public double? Step => _entityBomber?.Step;
        public int Width => _drawingWidth;
        public int Height => _drawingHeight;

        public void Init(int speed, double weight, Color bodyColor, EngineCount engines)
        {
            _entityBomber = new EntityBomber();
            _entityBomber.Init(speed, weight, bodyColor, engines);
            _startPosX = null;
            _startPosY = null;
        }

        public void SetPosition(int x, int y)
        {
            _startPosX = x;
            _startPosY = y;
        }

        public void MoveLeft()
        {
            if (_entityBomber is null || !_startPosX.HasValue) return;
            _startPosX -= (int)_entityBomber.Step;
        }

        public void MoveRight()
        {
            if (_entityBomber is null || !_startPosX.HasValue) return;
            _startPosX += (int)_entityBomber.Step;
        }

        public void MoveUp()
        {
            if (_entityBomber is null || !_startPosY.HasValue) return;
            _startPosY -= (int)_entityBomber.Step;
        }

        public void MoveDown()
        {
            if (_entityBomber is null || !_startPosY.HasValue) return;
            _startPosY += (int)_entityBomber.Step;
        }

        public void DrawTransport(Graphics g)
        {
            if (_entityBomber is null || !_startPosX.HasValue || !_startPosY.HasValue)
                return;

            int x = _startPosX.Value;
            int y = _startPosY.Value;
            Color color = _entityBomber.BodyColor;

            using Pen pen = new(Color.Black);
            using Brush bodyBrush = new SolidBrush(color);
            using Brush bombBrush = new SolidBrush(Color.Gray);
            using Brush engineBrush = new SolidBrush(Color.DarkGray);
            using Brush windowBrush = new SolidBrush(Color.LightBlue);

            // Фюзеляж
            g.FillRectangle(bodyBrush, x, y + 15, 100, 30);
            g.DrawRectangle(pen, x, y + 15, 100, 30);

            // Крылья
            g.FillRectangle(bodyBrush, x - 10, y + 20, 20, 20);
            g.FillRectangle(bodyBrush, x + 90, y + 20, 20, 20);
            g.DrawRectangle(pen, x - 10, y + 20, 20, 20);
            g.DrawRectangle(pen, x + 90, y + 20, 20, 20);

            // Хвост
            Point[] tail = new Point[]
            {
            new(x + 40, y),
            new(x + 60, y),
            new(x + 50, y + 15)
            };
            g.FillPolygon(bodyBrush, tail);
            g.DrawPolygon(pen, tail);

            // Кабина
            g.FillRectangle(windowBrush, x + 70, y + 10, 20, 10);
            g.DrawRectangle(pen, x + 70, y + 10, 20, 10);

            // Бомбы (всегда рисуются)
            g.FillEllipse(bombBrush, x + 20, y + 45, 8, 8);
            g.FillEllipse(bombBrush, x + 40, y + 45, 8, 8);
            g.FillEllipse(bombBrush, x + 60, y + 45, 8, 8);
            g.DrawEllipse(pen, x + 20, y + 45, 8, 8);
            g.DrawEllipse(pen, x + 40, y + 45, 8, 8);
            g.DrawEllipse(pen, x + 60, y + 45, 8, 8);

            // Топливные баки (всегда рисуются)
            g.FillRectangle(Brushes.DarkOliveGreen, x - 5, y - 5, 15, 10);
            g.FillRectangle(Brushes.DarkOliveGreen, x + 90, y - 5, 15, 10);
            g.DrawRectangle(pen, x - 5, y - 5, 15, 10);
            g.DrawRectangle(pen, x + 90, y - 5, 15, 10);

            // Двигатели (усложнение)
            int engineCount = (int)_entityBomber.Engines;
            int offset = 100 / (engineCount + 1);
            for (int i = 1; i <= engineCount; i++)
            {
                int engineX = x + i * offset - 5;
                g.FillRectangle(engineBrush, engineX, y + 30, 10, 15);
                g.DrawRectangle(pen, engineX, y + 30, 10, 15);
            }
        }
    }
}