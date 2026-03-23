using App.Interfaces;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Models;
using Domain.ValueObjects;

namespace App.Services;

public class ProductService(IUnitOfWork unitOfWork)
{
	public async Task<Product> Create(UserRole role, string name, decimal price, Measurement measurement, string address)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin);

		if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
		if (price < 0) throw new ArgumentOutOfRangeException(nameof(price));

		var product = new Product(name, price, measurement);
		var shelf = new Shelf(Address.From(address), product.Id);

		await unitOfWork.ProductRepository.Add(product);
		await unitOfWork.ShelfRepository.Add(shelf);
		await unitOfWork.SaveChangesAsync();

		return product;
	}

	public async Task Delete(UserRole role, Guid productId)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin);

		var product = await GetProduct(productId);

		var totalQuantity = unitOfWork.ShelfRepository.Query(true)
			.Where(x => x.ProductId == productId)
			.Sum(x => x.Quantity);

		if (totalQuantity > 0) throw new DomainRuleException("Cannot remove product with quantuti greater than zero.");

		unitOfWork.ProductRepository.Delete(product);
		await unitOfWork.SaveChangesAsync();
	}

	public async Task Rename(UserRole role, Guid productId, string newName)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin);

		if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentNullException(nameof(newName));

		var product = await GetProduct(productId);

		product.Rename(newName);
		await unitOfWork.SaveChangesAsync();
	}

	public async Task ChangePrice(UserRole role, Guid productId, decimal newPrice)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin);

		var product = await GetProduct(productId);

		product.ChangePrice(newPrice);
		await unitOfWork.SaveChangesAsync();
	}

	private async Task<Product> GetProduct(Guid id)
	{
		var product = await unitOfWork.ProductRepository.GetById(id);
		if (product is null) throw new NotFoundException(nameof(product));

		return product;
	}
}