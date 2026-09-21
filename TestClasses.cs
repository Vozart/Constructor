/*
У меня в мыслях пока такой вариант для генератора.
Нам определённо нужно создать классификацию задач (пример ниже).
Вариант данных (TaskData) и обращения к генератору (Generator).
Обобщённый интерфейс для обращения к конкретной задаче (ITask).
Проблема в том, что экземпляры не нужны (вроде бы), однако статические классы не хотят
 наследовать интерфейсы, поэтому я просто сделал приватный конструктор.
Примеры генераторов данных к первой пачке задач (Task_1_1 - Task_1_12).
*/

public class TaskData
{
    string _id;
    public string ID
    {
        get => _id;
        set
        {
            if (false) // Установить проверку id на корректность
                throw new SetIDException(value);
            _id = value;
        }
    }
    public string[] InputData;
    public string[] Answer;
}

public static class Generator
{
    public static TaskData Generate(string id)
    {
        var td = new TaskData { ID = id };
        // Генерация данных
        return td;
    }
}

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

public interface ITask
{
    public static void GenerateData(in TaskData td) { }
}
public class Task_1_1 : ITask
{
    private Task_1_1() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(10, 80);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 180 - 2 * inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_2 : ITask
{
    private Task_1_2() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(10, 80) * 2;
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = (180 - inputAngle) / 2;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_3 : ITask
{
    private Task_1_3() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(100, 170);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 2 * inputAngle - 180;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_4 : ITask
{
    private Task_1_4() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(10, 80) * 2;
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 90 + inputAngle / 2;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_5 : ITask
{
    private Task_1_5() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(5, 85);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 90 - inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_6 : ITask
{
    private Task_1_6() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(5, 40);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 45 - inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_7 : ITask
{
    private Task_1_7() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(5, 40);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 45 - inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_8 : ITask
{
    private Task_1_8() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(5, 40);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 45 - inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_9 : ITask
{
    private Task_1_9() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(5, 40);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 45 - inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_10 : ITask
{
    private Task_1_10() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(5, 40);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 90 - 2 * inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_11 : ITask
{
    private Task_1_11() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle1 = rnd.Next(10, 70); //BAD
        int inputAngle2 = rnd.Next(20, 160 - 2 * inputAngle1); //C
        td.InputData = new[] { inputAngle2.ToString(), inputAngle1.ToString() };
        int answerAngle = inputAngle1 + inputAngle2;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task_1_12 : ITask
{
    private Task_1_12() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle1 = rnd.Next(10, 70); //CAD
        int inputAngle2 = rnd.Next(20, 160 - 2 * inputAngle1); //C
        td.InputData = new[] { inputAngle2.ToString(), inputAngle1.ToString() };
        int answerAngle = 180 - 2 * inputAngle1 - inputAngle2;
        td.Answer = new[] { answerAngle.ToString() };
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