public class TaskData
{
    string _id;
    public string ID
    {
        get => _id;
        set
        { 
            foreach (string i in value.Split('.'))
                if (!int.TryParse(string input, out int result)) throw new SetIDException(value);
            _id = value;
        }
    }
    public string[] InputData;
    public string[] Answer;
}
