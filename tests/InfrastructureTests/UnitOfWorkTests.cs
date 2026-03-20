using Domain.Enums;
using Domain.Models;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureTests;

public class UnitOfWorkTests
{
	private readonly AppDbContext _db;
	private readonly UnitOfWork _uow;

	public UnitOfWorkTests()
	{
		_db = DbContextFixture.CreateDbContext();
		_uow = new UnitOfWork(_db);
	}

	#region Repository Initialization Tests
	[Fact]
	public void UserRepository_Should_NotBeNull_And_Cached()
	{
		var repo1 = _uow.UserRepository;
		var repo2 = _uow.UserRepository;

		Assert.NotNull(repo1);
		Assert.Same(repo1, repo2);
	}

	[Fact]
	public void DocumentRepository_Should_NotBeNull_And_Cached()
	{
		var repo1 = _uow.DocumentRepository;
		var repo2 = _uow.DocumentRepository;

		Assert.NotNull(repo1);
		Assert.Same(repo1, repo2);
	}

	[Fact]
	public void ProductRepository_Should_NotBeNull_And_Cached()
	{
		var repo1 = _uow.ProductRepository;
		var repo2 = _uow.ProductRepository;

		Assert.NotNull(repo1);
		Assert.Same(repo1, repo2);
	}

	[Fact]
	public void ShelfRepository_Should_NotBeNull_And_Cached()
	{
		var repo1 = _uow.ShelfRepository;
		var repo2 = _uow.ShelfRepository;

		Assert.NotNull(repo1);
		Assert.Same(repo1, repo2);
	}
	#endregion

	#region SaveChangesAsync Tests
	[Fact]
	public async Task SaveChangesAsync_Should_Save_Data()
	{
		var user = new User("login1", "pass", UserRole.Admin);
		_db.Users.Add(user);

		var affected = await _uow.SaveChangesAsync();
		Assert.Equal(1, affected);

		var fetched = await _db.Users.SingleOrDefaultAsync(u => u.Login == "login1");
		Assert.NotNull(fetched);
	}
	#endregion

	#region Repository + UnitOfWork Integration Tests
	[Fact]
	public async Task Can_Add_Document_Through_UnitOfWork()
	{
		var doc = new Document(DocumentType.Sale);
		await _uow.DocumentRepository.Add(doc);
		await _uow.SaveChangesAsync();

		var fetched = await _uow.DocumentRepository.GetById(doc.Id);
		Assert.NotNull(fetched);
		Assert.Equal(DocumentType.Sale, fetched!.Type);
	}

	[Fact]
	public async Task Can_Add_Product_Through_UnitOfWork()
	{
		var product = new Product("TestProduct", 10m, Measurement.pcs);
		await _uow.ProductRepository.Add(product);
		await _uow.SaveChangesAsync();

		var fetched = await _uow.ProductRepository.GetById(product.Id);
		Assert.NotNull(fetched);
		Assert.Equal("TestProduct", fetched!.Name);
	}

	[Fact]
	public async Task Can_Add_Shelf_Through_UnitOfWork()
	{
		var address = Domain.ValueObjects.Address.From("4A-03-11");
		var shelf = new Domain.Models.Shelf(address, Guid.NewGuid());

		await _uow.ShelfRepository.Add(shelf);
		await _uow.SaveChangesAsync();

		var fetched = await _uow.ShelfRepository.GetById(shelf.Id);
		Assert.NotNull(fetched);
		Assert.Equal(address, fetched!.Address);
	}

	[Fact]
	public async Task Can_Add_User_Through_UnitOfWork()
	{
		var user = new User("loginIntegration", "pass", UserRole.Admin);
		_db.Users.Add(user);
		await _uow.SaveChangesAsync();

		var fetched = await _uow.UserRepository.GetByLogin("loginIntegration");
		Assert.NotNull(fetched);
		Assert.Equal(user.Id, fetched!.Id);
	}
	#endregion
}