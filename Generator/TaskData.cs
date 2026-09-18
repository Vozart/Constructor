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
