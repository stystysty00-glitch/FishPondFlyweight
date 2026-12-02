using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace FishPondFlyweightLib
{
    /// <summary>
    /// Легковаговик (Flyweight): зберігає ВНУТРІШНІЙ (спільний, незмінний) стан виду рибки —
    /// назву виду, кольори луски й плавців, базові розміри та "важкі" графічні дані текстури/спрайту.
    /// Один екземпляр цього класу спільно використовується сотнями рибок одного виду.
    /// </summary>
    public class FishSpeciesFlyweight
    {
        // Імітація об'ємного ресурсу текстури/моделі виду (16 КБ на один вид риби)
        public const int TextureMemoryBytes = 16 * 1024;

        public string SpeciesName { get; }
        public Color BodyColor { get; }
        public Color FinColor { get; }
        public int BaseLength { get; }
        public int BaseHeight { get; }
        private readonly byte[] sharedTextureBuffer;

        public FishSpeciesFlyweight(string speciesName, Color bodyColor, Color finColor, int baseLength, int baseHeight)
        {
            SpeciesName = speciesName;
            BodyColor = bodyColor;
            FinColor = finColor;
            BaseLength = baseLength;
            BaseHeight = baseHeight;

            // Важкий масив даних створюється лише один раз для виду в межах фабрики легковаговиків
            sharedTextureBuffer = new byte[TextureMemoryBytes];
        }

        public int GetIntrinsicMemoryBytes() => sharedTextureBuffer.Length + 64;

        /// <summary>
        /// Відображає рибку на полотні ставка, приймаючи її ЗОВНІШНІЙ стан (координати, масштаб, напрямок).
        /// </summary>
        public void DrawFish(Graphics g, float x, float y, float scale, int direction)
        {
            float w = BaseLength * scale;
            float h = BaseHeight * scale;

            GraphicsState state = g.Save();
            g.TranslateTransform(x, y);
            if (direction < 0)
            {
                g.ScaleTransform(-1f, 1f);
            }

            using var bodyBrush = new SolidBrush(BodyColor);
            using var finBrush = new SolidBrush(FinColor);
            using var outlinePen = new Pen(Color.FromArgb(140, 30, 40, 50), 1.2f);

            // Хвостовий плавець
            PointF[] tail =
            {
                new PointF(-w * 0.42f, 0),
                new PointF(-w * 0.72f, -h * 0.45f),
                new PointF(-w * 0.72f, h * 0.45f)
            };
            g.FillPolygon(finBrush, tail);
            g.DrawPolygon(outlinePen, tail);

            // Спинний плавець
            PointF[] dorsal =
            {
                new PointF(-w * 0.12f, -h * 0.42f),
                new PointF(w * 0.08f, -h * 0.75f),
                new PointF(w * 0.20f, -h * 0.40f)
            };
            g.FillPolygon(finBrush, dorsal);

            // Тіло рибки
            var bodyRect = new RectangleF(-w * 0.48f, -h * 0.48f, w * 0.96f, h * 0.96f);
            g.FillEllipse(bodyBrush, bodyRect);
            g.DrawEllipse(outlinePen, bodyRect);

            // Око рибки
            float eyeSize = Math.Max(3f, h * 0.22f);
            g.FillEllipse(Brushes.White, w * 0.20f, -h * 0.20f, eyeSize, eyeSize);
            g.FillEllipse(Brushes.Black, w * 0.24f, -h * 0.16f, eyeSize * 0.55f, eyeSize * 0.55f);

            g.Restore(state);
        }
    }
}
