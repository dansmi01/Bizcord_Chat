using Bizcord.Web.Services.Implementations;
using Bizcord.Web.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
namespace Bizcord.Web.API;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly IMessageService _messages;
    public MessagesController(IMessageService messages) => _messages = messages;


    [HttpGet]
    public async Task<IActionResult> ByChannel([FromQuery]int channelId, [FromQuery]int take = 100)
        => Ok(await _messages.GetByChannelAsync(channelId, take));


    [HttpPost]
    public async Task<IActionResult> Create(CreateMessageDto dto)
    {
        var m = await _messages.CreateAsync(dto.UserId, dto.ChannelId, dto.Content);
        return Ok(new { m.Id });
    }
}