namespace Core;

public class TaskData
{
    string _id;
    public string ID
    {
        get => _id;
        set
        { 
            if (value is null) throw new ArgumentNullException(nameof(value));
            foreach (string i in value.Split('.'))
                if (!int.TryParse(i, out int result)) throw new ArgumentException("ID должен иметь вид: число.число.число и т.д. (например, 1.2.3).", nameof(value));
            _id = value;
        }
    }
    public string[] InputData { get; set; } = Array.Empty<string>();
    public string[] Answer    { get; set; } = Array.Empty<string>();
}
