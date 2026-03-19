using App.Exceptions;
using App.Interfaces;
using Domain.Enums;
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

		document.AddItem(product, quantity);

		await unitOfWork.SaveChangesAsync();
	}

	public async Task RemoveItem(UserRole role, Guid documentId, Guid productId)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin, UserRole.Seller, UserRole.Storekeeper);

		var document = await GetDocument(documentId);
		var product = await GetProduct(productId);

		document.RemoveItem(product);

		await unitOfWork.SaveChangesAsync();
	}

	public async Task ClearItems(UserRole role, Guid documentId)
	{
		AuthorizationService.RequireRole(role, UserRole.Admin, UserRole.Seller, UserRole.Storekeeper);

		var document = await GetDocument(documentId);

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