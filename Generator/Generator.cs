using Core;
using Generator.Tasks.Block1;
using Generator.Tasks.Block3;
namespace Generator;
/// <summary>
/// Реестр генераторов задач. По строковому идентификатору вида
/// <c>"1.1"</c>, <c>"3.5"</c> и т.п. находит нужный генератор,
/// создаёт <see cref="TaskData"/> и заполняет его данными.
/// </summary>
/// <remarks>
/// Класс статический: реестр фабрик строится один раз при первом обращении
/// к типу. Чтобы добавить новую задачу, достаточно дописать пару
/// <c>"id" = () => new SomeTask()</c> в <see cref="_factories"/>.
/// </remarks>
public static class Generator
{
    /// <summary>
    /// Таблица «идентификатор задачи → фабрика генератора».
    /// Ключ — строка вида <c>"задание.блок.тип"</c> (например <c>"1.1"</c>).
    /// Значение — функция без параметров, возвращающая новый экземпляр
    /// <see cref="ITask"/>.
    /// </summary>
    /// <remarks>
    /// Фабрики (а не готовые объекты) нужны, чтобы каждый вызов
    /// <see cref="Generate"/> получал свежий экземпляр генератора —
    /// это важно, если генератор когда-нибудь начнёт хранить состояние.
    /// </remarks>
    private static readonly Dictionary<string, Func<ITask>> _factories = new()
    {
        // Блок 1
        // 1. Углы треугольников
        ["1.1.1"] = () => new Tasks.Block1.Type1.Task1(),
        ["1.1.2"] = () => new Tasks.Block1.Type1.Task2(),
        ["1.1.3"] = () => new Tasks.Block1.Type1.Task3(),
        ["1.1.4"] = () => new Tasks.Block1.Type1.Task4(),
        ["1.1.5"] = () => new Tasks.Block1.Type1.Task5(),
        ["1.1.6"] = () => new Tasks.Block1.Type1.Task6(),
        ["1.1.7"] = () => new Tasks.Block1.Type1.Task7(),
        ["1.1.8"] = () => new Tasks.Block1.Type1.Task8(),
        ["1.1.9"] = () => new Tasks.Block1.Type1.Task9(),
        ["1.1.10"] = () => new Tasks.Block1.Type1.Task10(),
        ["1.1.11"] = () => new Tasks.Block1.Type1.Task11(),
        ["1.1.12"] = () => new Tasks.Block1.Type1.Task12(),
        // 2. Углы в четырёхугольниках
        ["1.2.1"] = () => new Tasks.Block1.Type2.Task1(),
        ["1.2.2"] = () => new Tasks.Block1.Type2.Task2(),
        ["1.2.3"] = () => new Tasks.Block1.Type2.Task3(),
        ["1.2.4"] = () => new Tasks.Block1.Type2.Task4(),
        ["1.2.5"] = () => new Tasks.Block1.Type2.Task5(),
        // 3. Площадь и Пифагор
        ["1.3.1"] = () => new Tasks.Block1.Type3.Task1(),
        ["1.3.2"] = () => new Tasks.Block1.Type3.Task2(),
        ["1.3.3"] = () => new Tasks.Block1.Type3.Task3(),
        ["1.3.4"] = () => new Tasks.Block1.Type3.Task4(),
        ["1.3.5"] = () => new Tasks.Block1.Type3.Task5(),
        ["1.3.6"] = () => new Tasks.Block1.Type3.Task6(),
        // 4. Подобные треугольники
        ["1.4.1"] = () => new Tasks.Block1.Type4.Task1(),
        ["1.4.2"] = () => new Tasks.Block1.Type4.Task2(),
        ["1.4.3"] = () => new Tasks.Block1.Type4.Task3(),
        ["1.4.4"] = () => new Tasks.Block1.Type4.Task4(),
        // 5. Триганометрия и Пифагор
        // 6. Вписанные и центральные углы
        // 7. Вписанная окружность
        // 8. Описанная окружность
        // 9. Расширенная теорема синусов... //Блок 3//1. Парал-ед...
        //Блок 3
        // 1. Параллелипипед
        //["3.1.1"] = ()=> new Tasks.Block3.Type1.Task1(),
        // 2.
    };

    /// <summary>
    /// Генерирует задачу по её идентификатору.
    /// </summary>
    /// <param name="id">
    /// Идентификатор задачи в формате <c>число.число[.число...]</c>,
    /// например <c>"1.1"</c>. Должен присутствовать в <see cref="_factories"/>.
    /// </param>
    /// <returns>
    /// Новый <see cref="TaskData"/> с заполненными <c>ID</c>,
    /// <see cref="TaskData.InputData"/> и <see cref="TaskData.Answer"/>.
    /// </returns>
    /// <exception cref="KeyNotFoundException">
    /// Бросается, если для переданного <paramref name="id"/> нет
    /// зарегистрированной фабрики.
    /// </exception>
    /// <example>
    /// <code>
    /// var td = Generator.Generate("1.1");
    /// Console.WriteLine(string.Join(", ", td.InputData)); // входные числа
    /// Console.WriteLine(string.Join(", ", td.Answer));    // правильный ответ
    /// </code>
    /// </example>
    public static TaskData Generate(string id)
    {
        // Ищем фабрику по id. Если нет — сообщаем, какую именно задачу
        // запрашивали, чтобы было проще отлаживать.
        if (!_factories.TryGetValue(id, out var factory))
            throw new KeyNotFoundException($"Задача '{id}' не найдена.");

        // Создаём контейнер, сразу проставляем ID, затем наполняем
        // его данными через сгенерированный экземпляр задачи.
        var td = new TaskData { ID = id };
        factory().GenerateData(td);
        return td;
    }
}