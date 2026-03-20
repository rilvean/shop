using App.Interfaces;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Models;
using Domain.ValueObjects;

namespace App.Services;

public class ShelfService(IUnitOfWork unitOfWork)
{
	public async Task<Shelf> Create(UserRole role, Address address, Guid productId, decimal quantity = default)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin, UserRole.Storekeeper);

		var shelf = new Shelf(address, productId, quantity);

		await unitOfWork.ShelfRepository.Add(shelf);
		await unitOfWork.SaveChangesAsync();

		return shelf;
	}

	public async Task Delete(UserRole role, Guid shelfId)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin, UserRole.Storekeeper);

		var shelf = await GetShelf(shelfId);

		unitOfWork.ShelfRepository.Delete(shelf);
		await unitOfWork.SaveChangesAsync();
	}

	public async Task ChangeQuantity(UserRole role, Guid shelfId, decimal newQuantity)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin, UserRole.Storekeeper);

		var shelf = await GetShelf(shelfId);

		shelf.ChangeQuantity(newQuantity);
		await unitOfWork.SaveChangesAsync();
	}

	public async Task ChangeProduct(UserRole role, Guid shelfId, Guid newProductId)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin, UserRole.Storekeeper);

		var shelf = await GetShelf(shelfId);

		shelf.ChangeProduct(newProductId);
		await unitOfWork.SaveChangesAsync();
	}

	public async Task ChangeAddress(UserRole role, Guid shelfId, Address newAddress)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin, UserRole.Storekeeper);

		var shelf = await GetShelf(shelfId);

		shelf.ChangeAddress(newAddress);
		await unitOfWork.SaveChangesAsync();
	}

	private async Task<Shelf> GetShelf(Guid id)
	{
		var shelf = await unitOfWork.ShelfRepository.GetById(id);
		if (shelf is null) throw new NotFoundException(nameof(shelf));

		return shelf;
	}
}
