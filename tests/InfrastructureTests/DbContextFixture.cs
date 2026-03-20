using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureTests;

static class DbContextFixture
{
	public static AppDbContext CreateDbContext()
	{
		var options = new DbContextOptionsBuilder<AppDbContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString())
			.Options;
		return new AppDbContext(options);
	}
}