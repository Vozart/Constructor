using System;

namespace Core
{
    /// <summary>
    /// Единый источник случайных чисел для всех генераторов задач.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <see cref="System.Random"/> в .NET при создании без параметров
    /// использует системное время как seed. Если создавать новый экземпляр
    /// в каждом вызове <c>GenerateData</c> (как было в ранних версиях),
    /// несколько задач, сгенерированных подряд, могут получить одинаковый
    /// seed и, как следствие, одинаковые числа.
    /// </para>
    /// <para>
    /// Чтобы этого избежать, все генераторы должны брать
    /// <see cref="Random"/> именно отсюда, а не создавать свой
    /// <c>new Random()</c>.
    /// </para>
    /// <para>
    /// Класс не потокобезопасен на уровне «получить воспроизводимую
    /// последовательность», но <see cref="System.Random"/> в .NET 6+
    /// безопасен для конкурентных вызовов <c>Next</c>.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var rnd = RandomProvider.Random;
    /// int angle = rnd.Next(10, 80);
    /// </code>
    /// </example>
    public static class RandomProvider
    {
        /// <summary>
        /// Общий экземпляр генератора псевдослучайных чисел.
        /// Инициализируется один раз при первом обращении к классу.
        /// </summary>
        public static readonly Random Random = new Random();
    }
   
}