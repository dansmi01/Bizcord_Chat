using Bizcord.Web.Data;
using Bizcord.Web.Services;
using Bizcord.Web.Shared.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bizcord.Web.Services.Implementations;

public class UserService : IUserService
{
    private readonly BizcordDbContext _db;
    public UserService(BizcordDbContext db) => _db = db;


    public async Task<User> CreateAsync(string userName, string? displayName, string? avatarUrl)
    {
        var user = new User { UserName = userName, DisplayName = displayName, AvatarUrl = avatarUrl };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }


    public Task<List<User>> GetAllAsync() => _db.Users.AsNoTracking().ToListAsync();


    public Task<User?> GetByIdAsync(int id) => _db.Users.FirstOrDefaultAsync(x => x.Id == id);
}