using Microsoft.AspNetCore.Mvc;
using MessagesWebApi.Models;

namespace MessagesWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private static readonly List<Message> Messages = new()
    {
        new Message
        {
            Id = 1,
            From = "user1@example.com",
            Text = "Привіт! Це перше тестове повідомлення.",
            DateTime = new DateTime(2026, 12, 6, 10, 0, 0)
        },
        new Message
        {
            Id = 2,
            From = "user2@example.com",
            Text = "Вітаю! Це друге тестове повідомлення.",
            DateTime = new DateTime(2026, 12, 6, 10, 30, 0)
        },
        new Message
        {
            Id = 3,
            From = "user1@example.com",
            Text = "Як справи?",
            DateTime = new DateTime(2026, 12, 6, 11, 0, 0)
        }
    };

    private static int _nextId = 4;

    [HttpGet]
    public ActionResult<IEnumerable<Message>> GetAll()
    {
        return Ok(Messages);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Message> GetById(int id)
    {
        var message = Messages.FirstOrDefault(m => m.Id == id);

        if (message == null)
            return NotFound(new { message = "Повідомлення не знайдено." });

        return Ok(message);
    }

    [HttpGet("sender")]
    public ActionResult<IEnumerable<Message>> GetBySender([FromQuery] string address)
    {
        if (string.IsNullOrWhiteSpace(address))
            return BadRequest(new { message = "Потрібно вказати адресу відправника." });

        var result = Messages
            .Where(m => string.Equals(m.From, address, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(result);
    }

    [HttpPost]
    public ActionResult<Message> Create([FromBody] Message message)
    {
        if (string.IsNullOrWhiteSpace(message.From) ||
            string.IsNullOrWhiteSpace(message.Text))
        {
            return BadRequest(new { message = "Адреса відправника та текст обов'язкові." });
        }

        var newMessage = new Message
        {
            Id = _nextId++,
            From = message.From,
            Text = message.Text,
            DateTime = DateTime.Now
        };

        Messages.Add(newMessage);

        return CreatedAtAction(nameof(GetById), new { id = newMessage.Id }, newMessage);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var message = Messages.FirstOrDefault(m => m.Id == id);

        if (message == null)
            return NotFound(new { message = "Повідомлення не знайдено." });

        Messages.Remove(message);

        return Ok(new { message = "Повідомлення успішно видалено." });
    }
}
