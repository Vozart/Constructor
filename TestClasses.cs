/*
У меня в мыслях пока такой вариант для генератора.
Нам определённо нужно создать классификацию задач (пример ниже).
Вариант данных (TaskData) и обращения к генератору (Generator).
Обобщённый интерфейс для обращения к конкретной задаче (ITaskGenerator).
Проблема в том, что экземпляры не нужны (вроде бы), однако статические классы не хотят
 наследовать интерфейсы, поэтому я просто сделал приватный конструктор.
Примеры генераторов данных к первой пачке задач (Task_1_1 - Task_1_12).
*/

/*
1. Углы треугольников
1.1. В р/б тр-ке дан угол при основании. Найти угол при вершине.
1.2. В р/б тр-ке дан угол при вершине. Найти угол при основании.
1.3. В р/б тр-ке дан внешний угол при основании. Найти угол при вершине.
1.4. В р/б тр-ке дан угол при вершине. Найти внешний угол при основании.
1.5. В пр/уг тр-ке дан угол. Найти второй угол медианы.
1.6. В пр/уг тр-ке дан угол. Найти угол между бис-сой и медианой.
1.7. В пр/уг тр-ке дан угол между бис-сой и медианой. Найти меньший угол тр-ка.
1.8. В пр/уг тр-ке дан угол. Найти угол между бис-сой и высотой.
1.9. В пр/уг тр-ке дан угол между бис-сой и высотой. Найти меньший угол тр-ка.
1.10. В пр/уг тр-ке дан угол. Найти угол между высотой и медианой.
1.11. В тр-ке ABC дан угол C и угол BAD (AD - бис-са). Найти угол ADB.
1.12. В тр-ке ABC дан угол C и угол CAD (AD - бис-са). Найти угол B.
*/

public interface ITaskGenerator
{
    string Id { get; }          // "1.1"
    string Block { get; }       // "1"
    string Statement { get; }   // текст условия
    void GenerateData(TaskData td);
}
public static class Generator
{
    internal static readonly Random Random = new Random();
    private static readonly Dictionary<string, Func<ITaskGenerator>> _factories = new()
    {
        ["1.1"]  = () => new Task_1_1(),
        ["1.2"]  = () => new Task_1_2(),
        ["1.3"]  = () => new Task_1_3(),
        ["1.4"]  = () => new Task_1_4(),
        ["1.5"]  = () => new Task_1_5(),
        ["1.6"]  = () => new Task_1_6(),
        ["1.7"]  = () => new Task_1_7(),
        ["1.8"]  = () => new Task_1_8(),
        ["1.9"]  = () => new Task_1_9(),
        ["1.10"] = () => new Task_1_10(),
        ["1.11"] = () => new Task_1_11(),
        ["1.12"] = () => new Task_1_12(),
    };

    public static TaskData Generate(string id)
    {
         if (!_factories.TryGetValue(id, out var factory))
            throw new KeyNotFoundException($"Задача с id '{id}' не найдена.");

        var td = new TaskData { ID = id };
        factory().GenerateData(td);
        return td;
    }
}
public class Task_1_1 : ITaskGenerator
{
     public string Id => "1.1";
    public string Block => "1";
    public string Statement => "В треугольнике ABC угол A равен X°, стороны AC и BC равны. Найдите угол C. Ответ дайте в градсах.";
    public void GenerateData(in TaskData td)
    {
        var rnd = Generator.Random;
        int inputAngle = rnd.Next(10, 80);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 180 - 2 * inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_2 : ITaskGenerator
{
        public void GenerateData(in TaskData td)
    {
        var rnd = Generator.Random;
        int inputAngle = rnd.Next(10, 80) * 2;
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = (180 - inputAngle) / 2;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_3 : ITaskGenerator
{
        public void GenerateData(in TaskData td)
    {
        var rnd = Generator.Random;
        int inputAngle = rnd.Next(100, 170);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 2 * inputAngle - 180;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_4 : ITaskGenerator
{
           public void GenerateData(in TaskData td)
    {
        var rnd = Generator.Random;
        int inputAngle = rnd.Next(10, 80) * 2;
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 90 + inputAngle / 2;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_5 : ITaskGenerator
{
           public void GenerateData(in TaskData td)
    {
        var rnd = Generator.Random;
        int inputAngle = rnd.Next(5, 85);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 90 - inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_6 : ITaskGenerator
{
           public void GenerateData(in TaskData td)
    {
        var rnd = Generator.Random;
        int inputAngle = rnd.Next(5, 40);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 45 - inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_7 : ITaskGenerator
{
           public void GenerateData(in TaskData td)
    {
        var rnd = Generator.Random;
        int inputAngle = rnd.Next(5, 40);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 45 - inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_8 : ITaskGenerator
{
           public void GenerateData(in TaskData td)
    {
        var rnd = Generator.Random;
        int inputAngle = rnd.Next(5, 40);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 45 - inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_9 : ITaskGenerator
{
           public void GenerateData(in TaskData td)
    {
        var rnd = Generator.Random;
        int inputAngle = rnd.Next(5, 40);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 45 - inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_10 : ITaskGenerator
{
           public void GenerateData(in TaskData td)
    {
        var rnd = Generator.Random;
        int inputAngle = rnd.Next(5, 40);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 90 - 2 * inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_11 : ITaskGenerator
{
    private const int BadMin     = 10;
    private const int BadMax     = 60;   // exclusive
    private const int CMin       = 20;
    private const int SafetyGap  = 10;   // запас, чтобы B > 0

    public void GenerateData(in TaskData td)
    {
        var rnd = Generator.Random;
        int bad  = rnd.Next(BadMin, BadMax);
        int maxC = 180 - 2 * bad - SafetyGap;
        int c    = rnd.Next(CMin, maxC);

        td.InputData = new[] { c.ToString(), bad.ToString() };
        td.Answer   = new[] { (bad + c).ToString() };
    }
}

public class Task_1_12 : ITaskGenerator
{
    private const int CadMin    = 10;
    private const int CadMax    = 60;
    private const int CMin      = 20;
    private const int SafetyGap = 10;

    public void GenerateData(in TaskData td)
    {
        var rnd = Generator.Random;
        int cad  = rnd.Next(CadMin, CadMax);        // ∠CAD
        int maxC = 180 - 2 * cad - SafetyGap;
        int c    = rnd.Next(CMin, maxC);            // ∠C

        td.InputData = new[] { c.ToString(), cad.ToString() };
        td.Answer   = new[] { (180 - 2 * cad - c).ToString() };  // ∠B
    }
}

/*
2. Углы в четырехугольниках
2.1. В тр-ке дан угол А. Найти угол DOE между высотами, выходящими из B и C
2.2. В тр-ке дан угол С. Найти угол AOB между биссектрисами из B и A
2.3. В парал-ме один угол больше другого на X градусов. Найти меньший угол
2.4. В парал-ме один угол больше другого на X градусов. Найти больший угол
2.5. В ромбе дан угол A. Найти угол BDC между диагональю и стороной. 
*/
/*
3.Площадь и Пифагор
3.1. В парал-ме даны стороны и высота к меньшей стороне. Найти вторую высоту
3.2. В парал-ме дана площадь. F - середина CD. Найти площадь тр-ка AFD
3.3  В парал-ме дана площадь. F - середина CD. Найти площадь тр-ции ABCF
3.4. В тр-ке даны 2 стороны и высота на большую из этих сторон. Найти высоту на вторую сторону
3.5. В р/б тр-ке дан угол при вершине и боковая сторона. Найти площадь треугольника 
3.6. В р/стор-м тр-ке дана высота. Найти сторону тр-ка
*/
/*
4. Подобные треугольики
4.1. Дана площадь тр-ка ABC. DE (ср. линяя) || AB. Найти площадь тр-ка CDE
4.2. Дана площадь тр-ка ABC. DE (ср. линяя) || AB. Найти площадь трап-ии ABDE
4.3. 
*/