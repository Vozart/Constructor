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
    void GenerateData(TaskData td);
}

public interface ITasksGenerator
{
    TaskData[] GenerateData((string, int)[] tcs);
    TaskData[] GenerateData(string[] taskIds);

}
public interface IPDFMaker
{
    byte[] GeneratePDF(TaskData[] tds);
    byte[] GeneratePDF(TaskData[][] variants);
    byte[] GeneratePDF((string, TaskData[])[] variants);
}