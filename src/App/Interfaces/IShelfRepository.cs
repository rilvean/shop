using App.Enums;
using Domain.Models;
using Domain.ValueObjects;

namespace App.Interfaces;

public interface IShelfRepository
{
	Task<Shelf?> GetById(Guid id);
	Task<Shelf?> GetByAddress(Address address);

	Task<IReadOnlyList<Shelf>> GetAll();
	Task<IReadOnlyList<Shelf>> GetAllSorted(ShelfSortBy sortBy = default, bool descending = default);

	IQueryable<Shelf> Query(bool tracking = default);

	Task Add(Shelf shelf);
	void Delete(Shelf shelf);
}