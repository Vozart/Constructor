namespace Core;
/// <summary>
/// Генератор одной задачи: умеет по запросу заполнять
/// <see cref="TaskData"/> входными данными и правильным ответом.
/// </summary>
/// <remarks>
/// Реализации этого интерфейса создаются через <see cref="Generator"/>
/// по строковому идентификатору задачи. Каждая реализация отвечает
/// ровно за один тип задачи (например, «1.1» или «3.5»).
/// </remarks>
public interface ITask
{
    /// <summary>
    /// Заполняет <see cref="TaskData.InputData"/> и <see cref="TaskData.Answer"/>
    /// случайными значениями, соответствующими данному типу задачи.
    /// </summary>
    /// <param name="td">
    /// Контейнер задачи. Поле <see cref="TaskData.ID"/> уже заполнено
    /// вызывающим кодом (см. <see cref="Generator.Generate"/>).
    /// Реализация должна записать в <see cref="TaskData.InputData"/>
    /// входные числа, а в <see cref="TaskData.Answer"/> — правильный ответ.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// Может быть брошено реализацией, если <paramref name="td"/> равен <c>null</c>.
    /// </exception>
    /// <example>
    /// Типичная реализация для задачи «1.1»:
    /// <code>
    /// public void GenerateData(TaskData td)
    /// {
    ///     var rnd = RandomProvider.Random;
    ///     int inputAngle = rnd.Next(10, 80);
    ///     td.InputData = new[] { inputAngle.ToString() };
    ///     td.Answer   = new[] { (180 - 2 * inputAngle).ToString() };
    /// }
    /// </code>
    /// </example>
    void GenerateData(TaskData td);
}