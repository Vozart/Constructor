using Core;
using Generator.Tasks.Block1;
using Generator.Tasks.Block3;
using System.Reflection;
using Core.Content;
namespace Generator;

/// <summary>
/// Запрос на генерацию нескольких задач одного типа.
/// </summary>
public class TaskRequest
{
    /// <summary>
    /// Идентификатор типа задачи (например, "1.1.1", "1.5.3", "3.1.1").
    /// </summary>
    public string TaskId { get; set; } = string.Empty;

    /// <summary>
    /// Сколько задач этого типа нужно сгенерировать.
    /// </summary>
    public int Count { get; set; } = 1;
}
/// <summary>
/// Запрос на генерацию одного варианта.
/// </summary>
public class VariantRequest
{
    /// <summary>
    /// Номер варианта (для отображения в заголовке).
    /// </summary>
    public int VariantNumber { get; set; }

    /// <summary>
    /// Список запросов на задачи, которые должны быть в этом варианте.
    /// </summary>
    public List<TaskRequest> Tasks { get; set; } = new();
}
/// <summary>
/// Общий запрос на генерацию набора вариантов.
/// </summary>
public class GenerationRequest
{
    /// <summary>
    /// Список вариантов для генерации.
    /// </summary>
    public List<VariantRequest> Variants { get; set; } = new();
}
/// <summary>
/// Результат генерации одного варианта.
/// </summary>
public class GeneratedVariant
{
    public int VariantNumber { get; set; }
    public List<TaskData> Tasks { get; set; } = new();
}
/// <summary>
/// Генерирует варианты заданий по запросу от GUI.
/// </summary>
public static class VariantGenerator
{
    /// <summary>
    /// Принимает запрос, возвращает готовые варианты с задачами и ответами.
    /// </summary>
    public static List<GeneratedVariant> Generate(GenerationRequest request)
    {
        var result = new List<GeneratedVariant>();

        foreach (var variantReq in request.Variants)
        {
            var variant = new GeneratedVariant
            {
                VariantNumber = variantReq.VariantNumber
            };

            foreach (var taskReq in variantReq.Tasks)
            {
                for (int i = 0; i < taskReq.Count; i++)
                {
                    TaskData td = TaskRegistry.Generate(taskReq.TaskId);

                    variant.Tasks.Add(new TaskData
                    {
                        ID = td.ID,
                        InputData = td.InputData,
                        Answer = td.Answer
                    });
                }
            }

            result.Add(variant);
        }

        return result;
    }
}

/// <summary>
/// Реестр генераторов задач. По строковому идентификатору вида
/// <c>"1.1.1"</c>, <c>"3.5.2"</c> и т.п. находит нужный генератор,
/// создаёт <see cref="TaskData"/> и заполняет его данными.
/// </summary>
/// <remarks>
/// Класс статический: реестр фабрик строится один раз при первом обращении
/// к типу. Чтобы добавить новую задачу, достаточно пометить её класс
/// атрибутом <see cref="TaskIdAttribute"/> — реестр подхватит её
/// автоматически через рефлексию.
/// </remarks>
public static class TaskRegistry
{
    /// <summary>
    /// Таблица «идентификатор задачи + фабрика генератора».
    /// Ключ — строка вида <c>"задание.блок.тип"</c> (например <c>"1.1"</c>).
    /// Значение — функция без параметров, возвращающая новый экземпляр
    /// <see cref="ITask"/>.
    /// </summary>
    /// <remarks>
    /// Фабрики (а не готовые объекты) нужны, чтобы каждый вызов
    /// <see cref="Generate"/> получал свежий экземпляр генератора —
    /// это важно, если генератор когда-нибудь начнёт хранить состояние.
    /// </remarks>
    private static readonly Dictionary<string, Func<ITask>> _factories = BuildFactories();

    /// <summary>
    /// Сканирует текущую сборку и строит таблицу фабрик:
    /// для каждого неабстрактного класса, реализующего <see cref="ITask"/>
    /// и помеченного <see cref="TaskIdAttribute"/>, регистрируется
    /// фабрика по его идентификатору.
    /// </summary>
    private static Dictionary<string, Func<ITask>> BuildFactories()
    {
        var result = new Dictionary<string, Func<ITask>>();

        foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
        {
            if (type.IsAbstract || !typeof(ITask).IsAssignableFrom(type))
                continue;

            var attr = type.GetCustomAttribute<TaskIdAttribute>();
            if (attr is null)
                continue;

            result[attr.Id] = () => (ITask)Activator.CreateInstance(type)!;
        }

        return result;
    }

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
    /// <example>
    /// <code>
    /// var td = TaskRegistry.Generate("1.1");
    /// Console.WriteLine(string.Join(", ", td.InputData)); // входные числа
    /// Console.WriteLine(string.Join(", ", td.Answer));    // правильный ответ
    /// </code>
    /// </example>
    public static TaskData Generate(string id)
    {
        // Ищет генератор по id. Если нет — сообщает, какую именно задачу
        // запрашивали, чтобы было проще отлаживать
        if (!_factories.TryGetValue(id, out var factory))
            throw new KeyNotFoundException($"Задача '{id}' не найдена.");

        // Создаём контейнер, сразу проставляем ID, затем наполняем
        // его данными через сгенерированный экземпляр задачи
        var td = new TaskData { ID = id };
        factory().GenerateData(td);
        return td;
    }


    public class AutoGenerator : ITasksGenerator
    {
        public TaskData[] GenerateData(string[] taskIds)
            => GenerateData(taskIds.Select(id => (id, 1)).ToArray());

        public TaskData[] GenerateData((string, int)[] taskSpecs)
        {
            if (taskSpecs is null || taskSpecs.Length == 0)
                return Array.Empty<TaskData>();

            var request = new GenerationRequest
            {
                Variants =
            {
                new VariantRequest
                {
                    VariantNumber = 1,
                    Tasks = taskSpecs
                        .Select(t => new TaskRequest { TaskId = t.Item1, Count = t.Item2 })
                        .ToList()
                }
            }
            };

            return VariantGenerator.Generate(request)
                .Single()
                .Tasks
                .ToArray();
        }
    }
}