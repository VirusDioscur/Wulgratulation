using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Wul
{
    internal class ClassCelebrate
    {
        public class ConfettiParticle
        {
            public float X { get; set; }
            public float Y { get; set; }
            public float VelocityX { get; set; }
            public float VelocityY { get; set; }
            public Color Color { get; set; }
            public int Size { get; set; }
            public bool IsActive { get; set; } = true;

            private static readonly Random _random = new Random();
            private static readonly Color[] Colors = {
        Color.Red, Color.Blue, Color.Green, Color.Yellow,
        Color.Purple, Color.Orange, Color.Pink, Color.Cyan };

            public ConfettiParticle(float startX, float startY, bool fromLeft)
            {
                X = startX; Y = startY;
                Size = _random.Next(5, 10);
                Color = Colors[_random.Next(Colors.Length)];

                if (fromLeft) { VelocityX = _random.Next(5, 15); VelocityY = _random.Next(-10, -2); }
                else { VelocityX = _random.Next(-15, -5); VelocityY = _random.Next(-10, -2); }
            }

            public ConfettiParticle(float startX, float startY)
            {
                X = startX;
                Y = startY;
                Size = _random.Next(5, 10);
                Color = Colors[_random.Next(Colors.Length)];

                // Генерируем случайный угол и скорость
                double angle = _random.NextDouble() * 2 * Math.PI; // от 0 до 360 градусов
                double speed = _random.Next(5, 15);

                VelocityX = (float)(Math.Cos(angle) * speed);
                VelocityY = (float)(Math.Sin(angle) * speed);
            }


            public void Update()
            {
                X += VelocityX;
                Y += VelocityY;
                VelocityY += 0.5f; // Гравитация

                // Если улетел за экран вниз или в стороны — деактивируем
                if (Y > Screen.PrimaryScreen.Bounds.Height ||
                    X < -50 || X > Screen.PrimaryScreen.Bounds.Width + 50)
                {
                    IsActive = false;
                }
            }

            public void Draw(Graphics g)
            {
                using (SolidBrush brush = new SolidBrush(Color))
                {
                    g.FillRectangle(brush, X, Y, Size, Size);
                }
            }
        }
    }
}
