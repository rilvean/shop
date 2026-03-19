using App.Exceptions;
using App.Interfaces;
using App.Services;
using Domain.Enums;
using Domain.Models;
using Moq;

namespace AppTests;

public class DocumentServiceTests
{
	private readonly Mock<IUnitOfWork> _uow = new();
	private readonly Mock<IDocumentRepository> _docRepo = new();
	private readonly Mock<IProductRepository> _productRepo = new();

	public DocumentServiceTests()
	{
		_uow.SetupGet(x => x.DocumentRepository).Returns(_docRepo.Object);
		_uow.SetupGet(x => x.ProductRepository).Returns(_productRepo.Object);
		_uow.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync(1);
	}

	[Fact]
	public async Task Create_Success()
	{
		var service = new DocumentService(_uow.Object);

		var doc = await service.Create(UserRole.Admin, DocumentType.Sale);

		Assert.NotNull(doc);
		Assert.Equal(DocumentType.Sale, doc.Type);
		_docRepo.Verify(x => x.Add(It.IsAny<Document>()), Times.Once);
	}

	[Fact]
	public async Task Create_NoAccess_Throws()
	{
		var service = new DocumentService(_uow.Object);

		await Assert.ThrowsAsync<AccessDeniedException>(() =>
			service.Create((UserRole)999));
	}

	[Fact]
	public async Task Delete_Success()
	{
		var doc = new Document();
		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>())).ReturnsAsync(doc);

		var service = new DocumentService(_uow.Object);

		await service.Delete(UserRole.Admin, Guid.NewGuid());

		_docRepo.Verify(x => x.Delete(doc), Times.Once);
	}

	[Fact]
	public async Task Delete_NotFound_Throws()
	{
		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync((Document)null!);

		var service = new DocumentService(_uow.Object);

		await Assert.ThrowsAsync<NotFoundException>(() =>
			service.Delete(UserRole.Admin, Guid.NewGuid()));
	}

	[Fact]
	public async Task AddItem_Success()
	{
		var doc = new Document();
		var product = new Product("p", 1, Measurement.pcs);

		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>())).ReturnsAsync(doc);
		_productRepo.Setup(x => x.GetById(It.IsAny<Guid>())).ReturnsAsync(product);

		var service = new DocumentService(_uow.Object);

		await service.AddItem(UserRole.Admin, Guid.NewGuid(), Guid.NewGuid(), 5);

		Assert.Single(doc.Items);
	}

	[Fact]
	public async Task AddItem_DocumentNotFound_Throws()
	{
		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync((Document)null!);

		var service = new DocumentService(_uow.Object);

		await Assert.ThrowsAsync<NotFoundException>(() =>
			service.AddItem(UserRole.Admin, Guid.NewGuid(), Guid.NewGuid(), 5));
	}

	[Fact]
	public async Task AddItem_ProductNotFound_Throws()
	{
		var doc = new Document();
		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>())).ReturnsAsync(doc);
		_productRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync((Product)null!);

		var service = new DocumentService(_uow.Object);

		await Assert.ThrowsAsync<NotFoundException>(() =>
			service.AddItem(UserRole.Admin, Guid.NewGuid(), Guid.NewGuid(), 5));
	}

	[Fact]
	public async Task RemoveItem_Success()
	{
		var product = new Product("p", 1, Measurement.pcs);
		var doc = new Document();
		doc.AddItem(product, 1);

		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>())).ReturnsAsync(doc);
		_productRepo.Setup(x => x.GetById(It.IsAny<Guid>())).ReturnsAsync(product);

		var service = new DocumentService(_uow.Object);

		await service.RemoveItem(UserRole.Admin, Guid.NewGuid(), Guid.NewGuid());

		Assert.Empty(doc.Items);
	}

	[Fact]
	public async Task ClearItems_Success()
	{
		var product = new Product("p", 1, Measurement.pcs);
		var doc = new Document();
		doc.AddItem(product, 1);

		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>())).ReturnsAsync(doc);

		var service = new DocumentService(_uow.Object);

		await service.ClearItems(UserRole.Admin, Guid.NewGuid());

		Assert.Empty(doc.Items);
	}
}