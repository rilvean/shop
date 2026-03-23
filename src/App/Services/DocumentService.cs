using App.Interfaces;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Models;

namespace App.Services;

public class DocumentService(IUnitOfWork unitOfWork)
{
	public async Task<Document> Create(UserRole role, DocumentType type = default)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin, UserRole.Seller, UserRole.Storekeeper);

		var document = new Document(type);

		await unitOfWork.DocumentRepository.Add(document);
		await unitOfWork.SaveChangesAsync();

		return document;
	}

	public async Task Delete(UserRole role, Guid documentId)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin, UserRole.Seller, UserRole.Storekeeper);

		var document = await GetDocument(documentId);

		unitOfWork.DocumentRepository.Delete(document);
		await unitOfWork.SaveChangesAsync();
	}

	public async Task AddItem(UserRole role, Guid documentId, Guid productId, decimal quantity)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin, UserRole.Seller, UserRole.Storekeeper);

		var document = await GetDocument(documentId);
		var product = await GetProduct(productId);

		var shelves = unitOfWork.ShelfRepository.Query(true)
			.Where(x => x.ProductId == productId)
			.ToList();

		if (!shelves.Any()) throw new NotFoundException(nameof(Shelf));

		var documentItem = new DocumentItem(documentId, productId, quantity, product.Price);

		document.AddItem(product, quantity);

		if (document.Type == DocumentType.Delivery)
		{
			var shelf = shelves.First();
			shelf.ChangeQuantity(shelf.Quantity + quantity);
		}
		else if (document.Type == DocumentType.Sale)
		{
			var remaining = quantity;

			foreach (var shelf in shelves)
			{
				if (shelf.Quantity >= remaining)
				{
					shelf.ChangeQuantity(shelf.Quantity - remaining);
					remaining = 0;
					break;
				}
				else
				{
					remaining -= shelf.Quantity;
					shelf.ChangeQuantity(0);
				}
			}

			if (remaining > 0)
				throw new ArgumentOutOfRangeException(nameof(quantity));
		}

		await unitOfWork.SaveChangesAsync();
	}

	public async Task RemoveItem(UserRole role, Guid documentId, Guid productId)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin, UserRole.Seller, UserRole.Storekeeper);

		var document = await GetDocument(documentId);
		var product = await GetProduct(productId);

		var item = document.Items.FirstOrDefault(x => x.ProductId == productId);
		if (item is null) throw new NotFoundException(nameof(item));

		var shelves = unitOfWork.ShelfRepository.Query(true)
			.Where(x => x.ProductId == productId)
			.ToList();

		if (!shelves.Any()) throw new NotFoundException(nameof(Shelf));

		var remaining = item.Quantity;

		if (document.Type == DocumentType.Sale)
		{
			var shelfCount = shelves.Count;
			var baseQty = Math.Floor(remaining / shelfCount * 1000) / 1000m;
			var remainder = remaining - baseQty * shelfCount;

			for (int i = 0; i < shelfCount; i++)
			{
				if (i == shelfCount - 1)
					baseQty += remainder;

				shelves[i].ChangeQuantity(shelves[i].Quantity + baseQty);
			}
		}
		else if (document.Type == DocumentType.Delivery)
		{
			foreach (var shelf in shelves)
			{
				if (shelf.Quantity >= remaining)
				{
					shelf.ChangeQuantity(shelf.Quantity - remaining);
					remaining = 0;
					break;
				}
				else
				{
					remaining -= shelf.Quantity;
					shelf.ChangeQuantity(0);
				}
			}

			if (remaining > 0)
				throw new ArgumentOutOfRangeException(nameof(item.Quantity), "Not enough stock to remove");
		}

		document.RemoveItem(product);

		await unitOfWork.SaveChangesAsync();
	}

	public async Task ClearItems(UserRole role, Guid documentId)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin, UserRole.Seller, UserRole.Storekeeper);

		var document = await GetDocument(documentId);

		foreach (var item in document.Items.ToList())
		{
			var shelves = unitOfWork.ShelfRepository.Query(true)
				.Where(x => x.ProductId == item.ProductId)
				.ToList();

			if (!shelves.Any()) throw new NotFoundException(nameof(Shelf));

			var remaining = item.Quantity;

			if (document.Type == DocumentType.Sale)
			{
				var shelfCount = shelves.Count;
				var baseQty = Math.Floor(remaining / shelfCount * 1000) / 1000m;
				var remainder = remaining - baseQty * shelfCount;

				for (int i = 0; i < shelfCount; i++)
				{
					if (i == shelfCount - 1)
						baseQty += remainder;

					shelves[i].ChangeQuantity(shelves[i].Quantity + baseQty);
				}
			}
			else if (document.Type == DocumentType.Delivery)
			{
				foreach (var shelf in shelves)
				{
					if (shelf.Quantity >= remaining)
					{
						shelf.ChangeQuantity(shelf.Quantity - remaining);
						remaining = 0;
						break;
					}
					else
					{
						remaining -= shelf.Quantity;
						shelf.ChangeQuantity(0);
					}
				}

				if (remaining > 0)
					throw new ArgumentOutOfRangeException(nameof(item.Quantity), "Not enough stock to remove");
			}
		}

		document.ClearItems();

		await unitOfWork.SaveChangesAsync();
	}

	private async Task<Document> GetDocument(Guid id)
	{
		var document = await unitOfWork.DocumentRepository.GetById(id);
		if (document is null) throw new NotFoundException(nameof(document));

		return document;
	}

	private async Task<Product> GetProduct(Guid id)
	{
		var product = await unitOfWork.ProductRepository.GetById(id);
		if (product is null) throw new NotFoundException(nameof(product));

		return product;
	}
}