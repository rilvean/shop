using App.Exceptions;
using App.Interfaces;
using App.Services;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Models;
using Domain.ValueObjects;
using Moq;

namespace AppTests;

public class DocumentServiceTests
{
	private readonly Mock<IUnitOfWork> _uow = new();
	private readonly Mock<IDocumentRepository> _docRepo = new();
	private readonly Mock<IProductRepository> _productRepo = new();
	private readonly Mock<IShelfRepository> _shelfRepo = new();

	public DocumentServiceTests()
	{
		_uow.SetupGet(x => x.DocumentRepository).Returns(_docRepo.Object);
		_uow.SetupGet(x => x.ProductRepository).Returns(_productRepo.Object);
		_uow.SetupGet(x => x.ShelfRepository).Returns(_shelfRepo.Object);
		_uow.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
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
	public async Task AddItem_Success_Delivery()
	{
		var doc = new Document(DocumentType.Delivery);
		var product = new Product("p", 1, Measurement.pcs);

		var shelves = new List<Shelf>
		{
			new Shelf(Address.From("1T-01-11"), product.Id, 10)
		};

		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(doc);

		_productRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(product);

		_shelfRepo.Setup(x => x.Query(true))
			.Returns(shelves.AsQueryable());

		var service = new DocumentService(_uow.Object);

		await service.AddItem(UserRole.Admin, Guid.NewGuid(), product.Id, 5);

		Assert.Single(doc.Items);
		Assert.Equal(15, shelves.First().Quantity);
	}

	[Fact]
	public async Task AddItem_Success_Sale()
	{
		var doc = new Document(DocumentType.Sale);
		var product = new Product("p", 1, Measurement.pcs);

		var shelves = new List<Shelf>
		{
			new Shelf(Address.From("1T-01-11"), product.Id, 10)
		};

		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(doc);

		_productRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(product);

		_shelfRepo.Setup(x => x.Query(true))
			.Returns(shelves.AsQueryable());

		var service = new DocumentService(_uow.Object);

		await service.AddItem(UserRole.Admin, Guid.NewGuid(), product.Id, 5);

		Assert.Single(doc.Items);
		Assert.Equal(5, shelves.First().Quantity);
	}

	[Fact]
	public async Task AddItem_Sale_FromMultipleShelves()
	{
		var doc = new Document(DocumentType.Sale);
		var product = new Product("p", 1, Measurement.pcs);

		var shelves = new List<Shelf>
		{
			new Shelf(Address.From("1T-01-11"), product.Id, 3),
			new Shelf(Address.From("2T-01-11"), product.Id, 4),
			new Shelf(Address.From("3T-01-11"), product.Id, 10)
		};

		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(doc);

		_productRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(product);

		_shelfRepo.Setup(x => x.Query(true))
			.Returns(shelves.AsQueryable());

		var service = new DocumentService(_uow.Object);

		await service.AddItem(UserRole.Admin, Guid.NewGuid(), product.Id, 5);

		Assert.Equal(0, shelves[0].Quantity);
		Assert.Equal(2, shelves[1].Quantity);
		Assert.Equal(10, shelves[2].Quantity);
	}

	[Fact]
	public async Task AddItem_Sale_NotEnough_Throws()
	{
		var doc = new Document(DocumentType.Sale);
		var product = new Product("p", 1, Measurement.pcs);

		var shelves = new List<Shelf>
		{
			new Shelf(Address.From("1T-01-11"), product.Id, 2)
		};

		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(doc);

		_productRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(product);

		_shelfRepo.Setup(x => x.Query(true))
			.Returns(shelves.AsQueryable());

		var service = new DocumentService(_uow.Object);

		await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
			service.AddItem(UserRole.Admin, Guid.NewGuid(), product.Id, 5));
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
	public async Task RemoveItem_Sale_ReturnsQuantityToShelf()
	{
		var product = new Product("p", 1, Measurement.pcs);
		var doc = new Document(DocumentType.Sale);
		doc.AddItem(product, 5);

		var shelves = new List<Shelf>
		{
			new Shelf(Address.From("1T-01-11"), product.Id, 10)
		};

		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(doc);

		_productRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(product);

		_shelfRepo.Setup(x => x.Query(true))
			.Returns(shelves.AsQueryable());

		var service = new DocumentService(_uow.Object);

		await service.RemoveItem(UserRole.Admin, Guid.NewGuid(), product.Id);

		Assert.Empty(doc.Items);
		Assert.Equal(15, shelves.First().Quantity);
	}

	[Fact]
	public async Task RemoveItem_Delivery_DecreasesShelfQuantity()
	{
		var product = new Product("p", 1, Measurement.pcs);
		var doc = new Document(DocumentType.Delivery);
		doc.AddItem(product, 5);

		var shelves = new List<Shelf>
		{
			new Shelf(Address.From("1T-01-11"), product.Id, 10)
		};

		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(doc);

		_productRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(product);

		_shelfRepo.Setup(x => x.Query(true))
			.Returns(shelves.AsQueryable());

		var service = new DocumentService(_uow.Object);

		await service.RemoveItem(UserRole.Admin, Guid.NewGuid(), product.Id);

		Assert.Empty(doc.Items);
		Assert.Equal(5, shelves.First().Quantity);
	}

	[Fact]
	public async Task RemoveItem_Delivery_NotEnough_Throws()
	{
		var product = new Product("p", 1, Measurement.pcs);
		var doc = new Document(DocumentType.Delivery);
		doc.AddItem(product, 10);

		var shelves = new List<Shelf>
		{
			new Shelf(Address.From("1T-01-11"), product.Id, 5)
		};

		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(doc);

		_productRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(product);

		_shelfRepo.Setup(x => x.Query(true))
			.Returns(shelves.AsQueryable());

		var service = new DocumentService(_uow.Object);

		await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
			service.RemoveItem(UserRole.Admin, Guid.NewGuid(), product.Id));
	}

	[Fact]
	public async Task ClearItems_Sale_ReturnsAllItemsToShelf()
	{
		var product = new Product("p", 1, Measurement.pcs);
		var doc = new Document(DocumentType.Sale);

		doc.AddItem(product, 3);
		doc.AddItem(product, 2);

		var shelves = new List<Shelf>
		{
			new Shelf(Address.From("1T-01-11"), product.Id, 10)
		};

		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(doc);

		_shelfRepo.Setup(x => x.Query(true))
			.Returns(shelves.AsQueryable());

		var service = new DocumentService(_uow.Object);

		await service.ClearItems(UserRole.Admin, Guid.NewGuid());

		Assert.Empty(doc.Items);
		Assert.Equal(15, shelves.First().Quantity);
	}

	[Fact]
	public async Task ClearItems_Delivery_DecreasesShelfQuantity()
	{
		var product = new Product("p", 1, Measurement.pcs);
		var doc = new Document(DocumentType.Delivery);

		doc.AddItem(product, 4);
		doc.AddItem(product, 1);

		var shelves = new List<Shelf>
		{
			new Shelf(Address.From("1T-01-11"), product.Id, 10)
		};

		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(doc);

		_shelfRepo.Setup(x => x.Query(true))
			.Returns(shelves.AsQueryable());

		var service = new DocumentService(_uow.Object);

		await service.ClearItems(UserRole.Admin, Guid.NewGuid());

		Assert.Empty(doc.Items);
		Assert.Equal(5, shelves.First().Quantity);
	}

	[Fact]
	public async Task ClearItems_Delivery_NotEnough_Throws()
	{
		var product = new Product("p", 1, Measurement.pcs);
		var doc = new Document(DocumentType.Delivery);

		doc.AddItem(product, 10);

		var shelves = new List<Shelf>
		{
			new Shelf(Address.From("1T-01-11"), product.Id, 5)
		};

		_docRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(doc);

		_shelfRepo.Setup(x => x.Query(true))
			.Returns(shelves.AsQueryable());

		var service = new DocumentService(_uow.Object);

		await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
			service.ClearItems(UserRole.Admin, Guid.NewGuid()));
	}
}