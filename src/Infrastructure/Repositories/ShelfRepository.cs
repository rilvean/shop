using App.Enums;
using App.Interfaces;
using Domain.Models;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ShelfRepository(AppDbContext db) : IShelfRepository
{
	public async Task Add(Shelf shelf)
	{
		await db.Shelves.AddAsync(shelf);
	}

	public void Delete(Shelf shelf)
	{
		db.Shelves.Remove(shelf);
	}

	public async Task<IReadOnlyList<Shelf>> GetAll()
	{
		return await Query().ToListAsync();
	}

	public async Task<IReadOnlyList<Shelf>> GetAllSorted(ShelfSortBy sortBy = ShelfSortBy.Address, bool descending = false)
	{
		var query = Query();

		query = sortBy switch
		{
			ShelfSortBy.Address
				=> descending ? query.OrderByDescending(x => x.Address)
					: query.OrderBy(x => x.Address),

			ShelfSortBy.Quantity
				=> descending ? query.OrderByDescending(x => x.Quantity)
					: query.OrderBy(x => x.Quantity),

			_ => query
		};

		return await query.ToListAsync();
	}

	public async Task<Shelf?> GetByAddress(Address address)
	{
		return await db.Shelves.SingleOrDefaultAsync(x => x.Address == address);
	}

	public async Task<Shelf?> GetById(Guid id)
	{
		return await db.Shelves.SingleOrDefaultAsync(x => x.Id == id);
	}

	public IQueryable<Shelf> Query(bool tracking = false)
	{
		return tracking
			? db.Shelves
			: db.Shelves.AsNoTracking();
	}
}