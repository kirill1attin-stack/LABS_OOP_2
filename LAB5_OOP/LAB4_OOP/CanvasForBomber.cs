using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB4_OOP
{
    public class CanvasForBomber
    {
        private DrawingBomber? _drawingBomber;
        private int? _canvasWidth;
        private int? _canvasHeight;

        public void SetPictureSize(int width, int height)
        {
            _canvasWidth = width;
            _canvasHeight = height;
        }

        public bool InsertBomber(DrawingBomber bomber)
        {
            if (!_canvasWidth.HasValue || !_canvasHeight.HasValue)
                return false;

            if (bomber.Width > _canvasWidth.Value || bomber.Height > _canvasHeight.Value)
                return false;

            _drawingBomber = bomber;
            return true;
        }

        public void SetBomberPosition(int x, int y)
        {
            if (!_canvasWidth.HasValue || !_canvasHeight.HasValue || _drawingBomber is null)
                return;

            // Корректировка, чтобы объект не выходил за границы
            x = Math.Max(0, Math.Min(x, _canvasWidth.Value - _drawingBomber.Width));
            y = Math.Max(0, Math.Min(y, _canvasHeight.Value - _drawingBomber.Height));

            _drawingBomber.SetPosition(x, y);
        }

        public bool MoveBomber(DirectionType direction)
        {
            if (!_canvasWidth.HasValue || !_canvasHeight.HasValue || _drawingBomber is null ||
                !_drawingBomber.PosX.HasValue || !_drawingBomber.PosY.HasValue || !_drawingBomber.Step.HasValue)
                return false;

            int newX = _drawingBomber.PosX.Value;
            int newY = _drawingBomber.PosY.Value;
            int step = (int)_drawingBomber.Step.Value;

            switch (direction)
            {
                case DirectionType.Left:
                    newX -= step;
                    break;
                case DirectionType.Right:
                    newX += step;
                    break;
                case DirectionType.Up:
                    newY -= step;
                    break;
                case DirectionType.Down:
                    newY += step;
                    break;
                default:
                    return false;
            }

            // Проверка границ
            if (newX < 0 || newX + _drawingBomber.Width > _canvasWidth.Value ||
                newY < 0 || newY + _drawingBomber.Height > _canvasHeight.Value)
                return false;

            switch (direction)
            {
                case DirectionType.Left:
                    _drawingBomber.MoveLeft();
                    break;
                case DirectionType.Right:
                    _drawingBomber.MoveRight();
                    break;
                case DirectionType.Up:
                    _drawingBomber.MoveUp();
                    break;
                case DirectionType.Down:
                    _drawingBomber.MoveDown();
                    break;
            }

            return true;
        }

        public Bitmap? DrawCanvas()
        {
            if (!_canvasWidth.HasValue || !_canvasHeight.HasValue)
                return null;

            Bitmap bmp = new(_canvasWidth.Value, _canvasHeight.Value);
            using Graphics g = Graphics.FromImage(bmp);
            _drawingBomber?.DrawTransport(g);
            return bmp;
        }
    }
}
