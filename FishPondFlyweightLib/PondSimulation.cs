using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;

namespace FishPondFlyweightLib
{
    /// <summary>
    /// Модель імітації ставка (Client): керує множиною рибок PondFish та взаємодіє з FishFlyweightFactory.
    /// </summary>
    public class PondSimulation
    {
        private readonly List<PondFish> fishes = new List<PondFish>();
        private readonly Random random = new Random();

        public FishFlyweightFactory Factory { get; } = new FishFlyweightFactory();
        public IReadOnlyList<PondFish> Fishes => fishes;

        public string AddFishBatch(string speciesName, int count, int pondWidth, int pondHeight)
        {
            if (count < 1) return string.Empty;

            int newFlyweights = 0;
            int reusedFlyweights = 0;

            for (int i = 0; i < count; i++)
            {
                var (flyweight, wasNew) = Factory.GetFishSpecies(speciesName);
                if (wasNew) newFlyweights++;
                else reusedFlyweights++;

                float x = random.Next(35, Math.Max(60, pondWidth - 35));
                float y = random.Next(25, Math.Max(45, pondHeight - 25));

                float speed = 1.2f + (float)random.NextDouble() * 2.4f;
                if (random.Next(2) == 0) speed = -speed;

                float vy = -0.7f + (float)random.NextDouble() * 1.4f;
                float scale = 0.80f + (float)random.NextDouble() * 0.45f;

                fishes.Add(new PondFish(x, y, speed, vy, scale, flyweight));
            }

            return
                $"Додано {count} шт. виду «{speciesName}» -> " +
                $"створено нових Flyweight: {newFlyweights}, взято з кешу фабрики: {reusedFlyweights}.";
        }

        public List<string> LoadPresetSet(int presetIndex, int pondWidth, int pondHeight)
        {
            ClearPond();
            var logs = new List<string>();

            if (presetIndex == 0)
            {
                // Набір 1: Мирний ставок
                logs.Add(AddFishBatch("Карась золотий", 35, pondWidth, pondHeight));
                logs.Add(AddFishBatch("Короп дзеркальний", 25, pondWidth, pondHeight));
            }
            else if (presetIndex == 1)
            {
                // Набір 2: Хижі риби
                logs.Add(AddFishBatch("Щука річкова", 15, pondWidth, pondHeight));
                logs.Add(AddFishBatch("Окунь смугастий", 35, pondWidth, pondHeight));
                logs.Add(AddFishBatch("Сом європейський", 10, pondWidth, pondHeight));
            }
            else
            {
                // Набір 3: Повна екосистема ставку (велика зграя 150 рибок)
                logs.Add(AddFishBatch("Карась золотий", 45, pondWidth, pondHeight));
                logs.Add(AddFishBatch("Короп дзеркальний", 30, pondWidth, pondHeight));
                logs.Add(AddFishBatch("Окунь смугастий", 40, pondWidth, pondHeight));
                logs.Add(AddFishBatch("Щука річкова", 20, pondWidth, pondHeight));
                logs.Add(AddFishBatch("Сом європейський", 15, pondWidth, pondHeight));
            }

            return logs;
        }

        public void ClearPond()
        {
            fishes.Clear();
            Factory.ResetStatistics();
        }

        public void StepSimulation(int pondWidth, int pondHeight)
        {
            foreach (PondFish fish in fishes)
            {
                fish.Move(pondWidth, pondHeight);
            }
        }

        public void RenderPond(Graphics g, int width, int height)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var waterBrush = new LinearGradientBrush(
                new Rectangle(0, 0, Math.Max(1, width), Math.Max(1, height)),
                Color.FromArgb(205, 236, 252),
                Color.FromArgb(135, 196, 230),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(waterBrush, 0, 0, width, height);
            }

            // Водорості на дні ставка
            using (var weedPen = new Pen(Color.FromArgb(130, 46, 139, 87), 3f))
            {
                for (int wx = 45; wx < width - 30; wx += 95)
                {
                    g.DrawBezier(weedPen, wx, height, wx - 10, height - 28, wx + 12, height - 52, wx - 4, height - 74);
                    g.DrawBezier(weedPen, wx + 12, height, wx + 22, height - 22, wx + 4, height - 42, wx + 16, height - 60);
                }
            }

            foreach (PondFish fish in fishes)
            {
                fish.Draw(g);
            }
        }

        public string GetMemoryStatisticsReport()
        {
            int totalFish = fishes.Count;
            int flyweightObjects = Factory.CreatedFlyweightsCount;

            long withoutFlyweightBytes = (long)totalFish * (FishSpeciesFlyweight.TextureMemoryBytes + PondFish.ExtrinsicMemoryBytes);
            long withFlyweightBytes =
                (long)flyweightObjects * FishSpeciesFlyweight.TextureMemoryBytes +
                (long)totalFish * PondFish.ExtrinsicMemoryBytes;

            long savedBytes = Math.Max(0, withoutFlyweightBytes - withFlyweightBytes);
            double savedPercent = withoutFlyweightBytes > 0
                ? (savedBytes * 100.0 / withoutFlyweightBytes)
                : 0.0;

            var sb = new StringBuilder();
            sb.AppendLine($"Усього рибок у ставку (PondFish)     : {totalFish} шт.");
            sb.AppendLine($"Унікальних об'єктів Flyweight у пулі : {flyweightObjects} шт.");
            sb.AppendLine($"Звернень до кешу (Cache Hits / Miss) : {Factory.CacheHits} / {Factory.CacheMisses}");
            sb.AppendLine($"Пам'ять БЕЗ патерну Легковаговик     : {withoutFlyweightBytes / 1024.0:F1} КБ");
            sb.AppendLine($"Пам'ять З патерном Легковаговик      : {withFlyweightBytes / 1024.0:F1} КБ");
            sb.AppendLine($"Зекономлено оперативної пам'яті      : {savedBytes / 1024.0:F1} КБ ({savedPercent:F1}%)");

            if (totalFish > 0)
            {
                string breakdown = string.Join(", ",
                    fishes.GroupBy(f => f.Species.SpeciesName)
                          .Select(grp => $"{grp.Key}: {grp.Count()}"));
                sb.Append($"Склад ставка: {breakdown}");
            }

            return sb.ToString();
        }
    }
}
