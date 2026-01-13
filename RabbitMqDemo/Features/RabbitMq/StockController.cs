using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RabbitMqDemo.Features.RabbitMq;
[Route("api/[controller]")]
[ApiController]
public class StockController : ControllerBase
{
    private readonly IRabbitMqPublisher _publisher;

    public StockController(IRabbitMqPublisher publisher)
    {
        _publisher = publisher;
    }

    [HttpPost]
    public async Task<IActionResult> Publish()
    {
        for (int i = 0; i < 10; i++)
        {
            var data = new
            {
                Symbol = $"AAPL_{i}",
                Price = (i % 2 == 0 ? 195.20 * i : 195.20 + i),
                Time = DateTime.UtcNow
            };

            await _publisher.PublishAsync(data);
        }

        return Ok("Message published");
    }
}
