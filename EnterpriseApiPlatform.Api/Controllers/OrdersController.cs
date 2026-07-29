using Azure.Messaging.ServiceBus;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseApiPlatform.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]
public class OrdersController : ControllerBase
{
    private readonly ServiceBusClient _client;

    public OrdersController(ServiceBusClient client)
    {
        _client = client;
    }

    [HttpPost]
    public async Task<IActionResult> Create()
    {
        var sender = _client.CreateSender("orders");

        await sender.SendMessageAsync(
            new ServiceBusMessage("Order created"));

        return Accepted(new { message = "Published to Service Bus" });
    }
}
