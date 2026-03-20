using Domain.Enums;
using Domain.Models;
using Infrastructure;
using Infrastructure.Repositories;

namespace InfrastructureTests;

public class UserRepositoryTests
{
	private readonly AppDbContext _db;
	private readonly UserRepository _repo;

	public UserRepositoryTests()
	{
		_db = DbContextFixture.CreateDbContext();
		_repo = new UserRepository(_db);
	}

	[Fact]
	public async Task GetByLogin_Should_Return_User()
	{
		var user = new User("login1", "pass", UserRole.Admin);
		_db.Users.Add(user);
		await _db.SaveChangesAsync();

		var fetched = await _repo.GetByLogin("login1");
		Assert.NotNull(fetched);
		Assert.Equal(user.Id, fetched!.Id);
	}

	[Fact]
	public async Task GetByLogin_Should_Return_Null_If_NotFound()
	{
		var fetched = await _repo.GetByLogin("missing");
		Assert.Null(fetched);
	}
}