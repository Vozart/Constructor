public class TaskData
{
    string _id;
    public string ID
    {
        get => _id;
        set
        {
            
            int.TryParse(string input, out T result)
            if (false) // Установить проверку id на корректность
                throw new SetIDException(value);
            _id = value;
        }
    }
    public string[] InputData;
    public string[] Answer;
}
