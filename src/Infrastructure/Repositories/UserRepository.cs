using App.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
	public async Task<User?> GetByLogin(string login)
	{
		return await db.Users.SingleOrDefaultAsync(x => x.Login == login);
	}
}