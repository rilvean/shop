using Domain.Models;
using Domain.ValueObjects;
using Infrastructure;
using Infrastructure.Repositories;

namespace InfrastructureTests;

public class ShelfRepositoryTests
{
	private readonly AppDbContext _db;
	private readonly ShelfRepository _repo;

	public ShelfRepositoryTests()
	{
		_db = DbContextFixture.CreateDbContext();
		_repo = new ShelfRepository(_db);
	}

	[Fact]
	public async Task Add_Should_Add_Shelf()
	{
		var address = Address.From("4A-03-11");
		var shelf = new Shelf(address, Guid.NewGuid());

		await _repo.Add(shelf);
		await _db.SaveChangesAsync();

		var saved = await _repo.GetById(shelf.Id);
		Assert.NotNull(saved);
		Assert.Equal(address, saved!.Address);
	}

	[Fact]
	public async Task Delete_Should_Remove_Shelf()
	{
		var shelf = new Shelf(Address.From("4A-01-01"), Guid.NewGuid());
		await _repo.Add(shelf);
		await _db.SaveChangesAsync();

		_repo.Delete(shelf);
		await _db.SaveChangesAsync();

		var saved = await _repo.GetById(shelf.Id);
		Assert.Null(saved);
	}

	[Fact]
	public async Task GetByAddress_Should_Work()
	{
		var address = Address.From("4A-02-02");
		var shelf = new Shelf(address, Guid.NewGuid());
		await _repo.Add(shelf);
		await _db.SaveChangesAsync();

		var fetched = await _repo.GetByAddress(address);
		Assert.NotNull(fetched);
		Assert.Equal(shelf.Id, fetched!.Id);
	}
}