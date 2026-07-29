using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace EnterpriseApiPlatform.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/products")]
[ApiVersion("1.0")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IConnectionMultiplexer _redis;

    public ProductsController(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var db = _redis.GetDatabase();

        var cached = await db.StringGetAsync("products");

        if (cached.HasValue)
            return Ok(new { source = "redis", data = cached.ToString() });

        var data = "[{ 'id':1, 'name':'Laptop'}]";

        await db.StringSetAsync("products", data, TimeSpan.FromMinutes(5));

        return Ok(new { source = "api", data });
    }
}
