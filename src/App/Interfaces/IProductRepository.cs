using App.Enums;
using Domain.Models;

namespace App.Interfaces;

public interface IProductRepository
{
	Task<Product?> GetById(Guid id);
	Task<Product?> GetByName(string name);

	Task<IReadOnlyList<Product>> GetAll();
	Task<IReadOnlyList<Product>> GetAllSorted(ProductSortBy sortBy = default, bool descending = default);

	IQueryable<Product> Query(bool tracking = default);

	Task Add(Product product);
	void Delete(Product product);
}