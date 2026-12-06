namespace MessagesWebApi.Models;

public class Message
{
    public int Id { get; set; }
    public string From { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public DateTime DateTime { get; set; }
}
