using System;
using System.Collections.Generic;
using System.Drawing;

namespace FishPondFlyweightLib
{
    /// <summary>
    /// Фабрика легковаговиків (FlyweightFactory):
    /// керує пулом об'єктів FishSpeciesFlyweight і гарантує повторне використання вже створених видів рибок.
    /// </summary>
    public class FishFlyweightFactory
    {
        private readonly Dictionary<string, FishSpeciesFlyweight> cache = new Dictionary<string, FishSpeciesFlyweight>();

        public int CacheHits { get; private set; }
        public int CacheMisses { get; private set; }
        public int CreatedFlyweightsCount => cache.Count;

        public IReadOnlyDictionary<string, FishSpeciesFlyweight> CachedSpecies => cache;

        public static readonly string[] AvailableSpecies =
        {
            "Карась золотий",
            "Короп дзеркальний",
            "Щука річкова",
            "Окунь смугастий",
            "Сом європейський"
        };

        /// <summary>
        /// Повертає існуючий легковаговик виду з пулу або створює новий, якщо такий вид запитується вперше.
        /// </summary>
        public (FishSpeciesFlyweight Flyweight, bool WasCreatedNew) GetFishSpecies(string speciesName)
        {
            if (string.IsNullOrWhiteSpace(speciesName))
                throw new ArgumentException("Не вказано назву виду рибки.", nameof(speciesName));

            if (cache.TryGetValue(speciesName, out FishSpeciesFlyweight existing))
            {
                CacheHits++;
                return (existing, false);
            }

            FishSpeciesFlyweight created = CreateSpeciesDefinition(speciesName);
            cache[speciesName] = created;
            CacheMisses++;
            return (created, true);
        }

        public void ResetStatistics()
        {
            cache.Clear();
            CacheHits = 0;
            CacheMisses = 0;
        }

        private static FishSpeciesFlyweight CreateSpeciesDefinition(string speciesName)
        {
            return speciesName switch
            {
                "Карась золотий" => new FishSpeciesFlyweight(
                    "Карась золотий",
                    Color.FromArgb(245, 170, 35),
                    Color.FromArgb(230, 95, 25),
                    baseLength: 28,
                    baseHeight: 16),

                "Короп дзеркальний" => new FishSpeciesFlyweight(
                    "Короп дзеркальний",
                    Color.FromArgb(195, 155, 95),
                    Color.FromArgb(150, 105, 55),
                    baseLength: 36,
                    baseHeight: 19),

                "Щука річкова" => new FishSpeciesFlyweight(
                    "Щука річкова",
                    Color.FromArgb(85, 140, 80),
                    Color.FromArgb(60, 100, 55),
                    baseLength: 46,
                    baseHeight: 13),

                "Окунь смугастий" => new FishSpeciesFlyweight(
                    "Окунь смугастий",
                    Color.FromArgb(105, 165, 110),
                    Color.FromArgb(225, 75, 50),
                    baseLength: 26,
                    baseHeight: 15),

                "Сом європейський" => new FishSpeciesFlyweight(
                    "Сом європейський",
                    Color.FromArgb(95, 105, 125),
                    Color.FromArgb(65, 75, 90),
                    baseLength: 48,
                    baseHeight: 17),

                _ => new FishSpeciesFlyweight(
                    speciesName,
                    Color.SteelBlue,
                    Color.DodgerBlue,
                    baseLength: 30,
                    baseHeight: 15)
            };
        }
    }
}
