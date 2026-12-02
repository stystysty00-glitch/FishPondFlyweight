using System;
using System.Drawing;

namespace FishPondFlyweightLib
{
    /// <summary>
    /// Контекст (Context): окрема рибка у ставку.
    /// Зберігає лише легкий ЗОВНІШНІЙ стан (координати X, Y, швидкість, масштаб)
    /// та посилання на спільний об'єкт легковаговика FishSpeciesFlyweight.
    /// </summary>
    public class PondFish
    {
        public const int ExtrinsicMemoryBytes = 32;

        public float X { get; private set; }
        public float Y { get; private set; }
        public float VelocityX { get; private set; }
        public float VelocityY { get; private set; }
        public float Scale { get; }

        /// <summary>
        /// Посилання на спільний об'єкт внутрішнього стану (Flyweight).
        /// </summary>
        public FishSpeciesFlyweight Species { get; }

        public PondFish(float x, float y, float velocityX, float velocityY, float scale, FishSpeciesFlyweight species)
        {
            X = x;
            Y = y;
            VelocityX = velocityX;
            VelocityY = velocityY;
            Scale = scale;
            Species = species ?? throw new ArgumentNullException(nameof(species));
        }

        public void Move(int pondWidth, int pondHeight)
        {
            X += VelocityX;
            Y += VelocityY;

            float marginX = 24f;
            float marginY = 18f;

            if (X < marginX)
            {
                X = marginX;
                VelocityX = Math.Abs(VelocityX);
            }
            else if (X > pondWidth - marginX)
            {
                X = pondWidth - marginX;
                VelocityX = -Math.Abs(VelocityX);
            }

            if (Y < marginY)
            {
                Y = marginY;
                VelocityY = Math.Abs(VelocityY);
            }
            else if (Y > pondHeight - marginY)
            {
                Y = pondHeight - marginY;
                VelocityY = -Math.Abs(VelocityY);
            }
        }

        public void Draw(Graphics g)
        {
            int dir = VelocityX >= 0 ? 1 : -1;
            Species.DrawFish(g, X, Y, Scale, dir);
        }
    }
}
