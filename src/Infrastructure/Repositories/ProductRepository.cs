using App.Enums;
using App.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepository(AppDbContext db) : IProductRepository
{
	public async Task Add(Product product)
	{
		await db.Products.AddAsync(product);
	}

	public void Delete(Product product)
	{
		db.Products.Remove(product);
	}

	public async Task<IReadOnlyList<Product>> GetAll()
	{
		return await Query().ToListAsync();
	}

	public async Task<IReadOnlyList<Product>> GetAllSorted(ProductSortBy sortBy = ProductSortBy.Name, bool descending = false)
	{
		var query = Query();

		query = sortBy switch
		{
			ProductSortBy.Name
				=> descending ? query.OrderByDescending(x => x.Name)
					: query.OrderBy(x => x.Name),

			ProductSortBy.Price
				=> descending ? query.OrderByDescending(x => x.Price)
					: query.OrderBy(x => x.Price),

			_ => query
		};

		return await query.ToListAsync();
	}

	public async Task<Product?> GetById(Guid id)
	{
		return await db.Products.SingleOrDefaultAsync(x => x.Id == id);
	}

	public async Task<Product?> GetByName(string name)
	{
		return await db.Products.SingleOrDefaultAsync(x => x.Name.ToLower() == name.ToLower());
	}

	public IQueryable<Product> Query(bool tracking = false)
	{
		return tracking
			? db.Products
			: db.Products.AsNoTracking();
	}
}