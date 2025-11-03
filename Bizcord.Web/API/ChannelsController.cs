using Bizcord.Web.Services.Implementations;
using Bizcord.Web.Services;
using Bizcord.Web.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Bizcord.Web.API;

[ApiController]
[Route("api/[controller]")]
public class ChannelsController : ControllerBase
{
    private readonly IChannelService _channels;
    public ChannelsController(IChannelService channels) => _channels = channels;


    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _channels.GetAllAsync());


    [HttpPost]
    public async Task<IActionResult> Create(CreateChannelDto dto)
    {
        var c = await _channels.CreateAsync(dto.Name);
        return Ok(c);
    }
}