namespace Inheritance;

public class Text : PresentationObject
{
    public int FontSize { get; set; }
    public string FontName { get; set; } = "Arial";

    public void AddHyperLink(string url)
    {
        Console.WriteLine($"{url} - {FontSize}");
    }
}