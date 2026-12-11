namespace GUI.Content.Templates;

public class EmptyTemplate : Template
{
	public EmptyTemplate()
	{
		name = "Пустой";
	}
}

public class AllOneTemplate : Template
{
	public AllOneTemplate() : base(1)
	{
		name = "Всё по одному";
	}
}