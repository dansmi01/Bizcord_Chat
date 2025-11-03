using Bizcord.Web.Services;
using Bizcord.Web.Services.Implementations;
using Bizcord.Web.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Bizcord.Web.API;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _users;
    public UsersController(IUserService users) => _users = users;


    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _users.GetAllAsync());


    [HttpPost]
    public async Task<IActionResult> Create(CreateUserDto dto)
    {
        var u = await _users.CreateAsync(dto.UserName, dto.DisplayName, dto.AvatarUrl);
        return Ok(u);
    }
}