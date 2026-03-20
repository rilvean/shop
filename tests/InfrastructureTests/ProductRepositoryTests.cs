using App.Enums;
using Domain.Enums;
using Domain.Models;
using Infrastructure;
using Infrastructure.Repositories;

namespace InfrastructureTests;

public class ProductRepositoryTests
{
	private readonly AppDbContext _db;
	private readonly ProductRepository _repo;

	public ProductRepositoryTests()
	{
		_db = DbContextFixture.CreateDbContext();
		_repo = new ProductRepository(_db);
	}

	[Fact]
	public async Task Add_Should_Add_Product()
	{
		var product = new Product("TestProduct", 10m, Measurement.pcs);
		await _repo.Add(product);
		await _db.SaveChangesAsync();

		var saved = await _repo.GetById(product.Id);
		Assert.NotNull(saved);
		Assert.Equal("TestProduct", saved!.Name);
	}

	[Fact]
	public async Task Delete_Should_Remove_Product()
	{
		var product = new Product("ToDelete", 5m, Measurement.pcs);
		await _repo.Add(product);
		await _db.SaveChangesAsync();

		_repo.Delete(product);
		await _db.SaveChangesAsync();

		var saved = await _repo.GetById(product.Id);
		Assert.Null(saved);
	}

	[Fact]
	public async Task GetByName_Should_Be_Case_Insensitive()
	{
		var product = new Product("CaseTest", 5m, Measurement.pcs);
		await _repo.Add(product);
		await _db.SaveChangesAsync();

		var fetched = await _repo.GetByName("casetest");
		Assert.NotNull(fetched);
		Assert.Equal(product.Id, fetched!.Id);
	}

	[Fact]
	public async Task GetAllSorted_Should_Sort_Correctly()
	{
		var p1 = new Product("A", 10m, Measurement.pcs);
		var p2 = new Product("B", 5m, Measurement.pcs);
		await _repo.Add(p1);
		await _repo.Add(p2);
		await _db.SaveChangesAsync();

		var byNameAsc = await _repo.GetAllSorted(ProductSortBy.Name);
		Assert.Equal("A", byNameAsc.First().Name);

		var byPriceDesc = await _repo.GetAllSorted(ProductSortBy.Price, true);
		Assert.Equal(10m, byPriceDesc.First().Price);
	}
}