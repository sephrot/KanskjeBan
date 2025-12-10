namespace api.Models;

public class Card
{
    public int CardId { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool ToDo = false;
    public bool InProgress = false;
    public bool Done = false;
}
