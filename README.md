# Імітація рибок у ставку — Патерн проєктування «Легковаговик» (Flyweight, C# / .NET)

Навчальний проєкт мовою **C#**, який демонструє реалізацію структурного патерну **«Легковаговик» (Flyweight)** на прикладі візуальної симуляції ставка з різними наборами та сотнями рибок.

Усі класи патерну винесені в окрему DLL-бібліотеку **`FishPondFlyweightLib`**, а візуальний інтерфейс реалізовано на стандартних елементах **Windows Forms (`FishPondFlyweightApp`)**.

---

## Діаграма класів UML

![Діаграма класів патерну Легковаговик](Діаграма_класів_Легковаговик.png)

---

## Розподіл стану в патерні Легковаговик (`FishPondFlyweightLib.dll`)

1. **`FishSpeciesFlyweight` (`Flyweight` — внутрішній спільний стан):**
   - зберігає незмінні дані цілого виду риб: `SpeciesName` (Карась золотий, Короп дзеркальний, Щука річкова, Окунь смугастий, Сом європейський), `BodyColor`, `FinColor`, `BaseLength`, `BaseHeight` та спільний текстурний буфер `sharedTextureBuffer` (`16 КБ`);
   - метод `DrawFish(Graphics g, float x, float y, float scale, int direction)` малює рибку за переданими зовнішніми координатами.
2. **`FishFlyweightFactory` (`FlyweightFactory` — фабрика і кеш):**
   - зберігає словник `Dictionary<string, FishSpeciesFlyweight> cache`;
   - метод `GetFishSpecies(speciesName)` повертає існуючий легковаговик із кешу (`CacheHits`) або створює його лише один раз при першому зверненні (`CacheMisses`).
3. **`PondFish` (`Context` — зовнішній унікальний стан):**
   - зберігає індивідуальні координати `X`, `Y`, вектор швидкості `VelocityX`, `VelocityY`, масштаб `Scale` та посилання на спільний `FishSpeciesFlyweight Species`.
4. **`PondSimulation` (`Client`):**
   - керує наборами рибок у ставку, оновлює їхній рух у реальному часі та обчислює фактичну економію оперативної пам'яті завдяки патерну Легковаговик.

---

## Як запустити проєкт

```bash
dotnet build FishPondFlyweight.sln
dotnet run --project FishPondFlyweightApp/FishPondFlyweightApp.csproj
```
