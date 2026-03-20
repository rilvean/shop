using App.Exceptions;
using App.Interfaces;
using App.Services;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Models;
using Domain.ValueObjects;
using Moq;

namespace AppTests;

public class ProductServiceTests
{
	private readonly Mock<IUnitOfWork> _uow = new();
	private readonly Mock<IProductRepository> _repo = new();
	private readonly Mock<IShelfRepository> _shelfRepo = new();

	public ProductServiceTests()
	{
		_uow.SetupGet(x => x.ProductRepository).Returns(_repo.Object);
		_uow.SetupGet(x => x.ShelfRepository).Returns(_shelfRepo.Object);
		_uow.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
	}

	[Fact]
	public async Task Create_Success()
	{
		var service = new ProductService(_uow.Object);

		var product = await service.Create(UserRole.Admin, "p", 10, Measurement.kg, "1T-01-11");

		Assert.Equal("p", product.Name);
	}

	[Fact]
	public async Task Create_InvalidName_Throws()
	{
		var service = new ProductService(_uow.Object);

		await Assert.ThrowsAsync<ArgumentNullException>(() =>
			service.Create(UserRole.Admin, "", 10, Measurement.kg, "1T-01-11"));
	}

	[Fact]
	public async Task Create_InvalidPrice_Throws()
	{
		var service = new ProductService(_uow.Object);

		await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
			service.Create(UserRole.Admin, "p", -1, Measurement.kg, "1T-01-11"));
	}

	[Fact]
	public async Task Create_NoAccess_Throws()
	{
		var service = new ProductService(_uow.Object);

		await Assert.ThrowsAsync<AccessDeniedException>(() =>
			service.Create(UserRole.Seller, "p", 10, Measurement.kg, "1T-01-11"));
	}

	[Fact]
	public async Task Delete_Success()
	{
		var product = new Product("p", 1, Measurement.pcs);
		_repo.Setup(x => x.GetById(It.IsAny<Guid>())).ReturnsAsync(product);

		var service = new ProductService(_uow.Object);

		await service.Delete(UserRole.Admin, Guid.NewGuid());

		_repo.Verify(x => x.Delete(product), Times.Once);
	}

	[Fact]
	public async Task Delete_NotFound_Throws()
	{
		_repo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync((Product)null!);

		var service = new ProductService(_uow.Object);

		await Assert.ThrowsAsync<NotFoundException>(() =>
			service.Delete(UserRole.Admin, Guid.NewGuid()));
	}

	[Fact]
	public async Task Delete_ProductWithQuantityGreaterThanZero_Throws()
	{
		var product = new Product("test", 10, Measurement.pcs);
		var shelf = new Shelf(Address.From("7E-27-01"), product.Id, 5);

		_repo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync(product);

		var shelves = new List<Shelf> { shelf }.AsQueryable();
		_uow.Setup(x => x.ShelfRepository.Query(true)).Returns(shelves);

		var service = new ProductService(_uow.Object);

		await Assert.ThrowsAsync<DomainRuleException>(() =>
			service.Delete(UserRole.Admin, product.Id));
	}

	[Fact]
	public async Task Rename_Success()
	{
		var product = new Product("old", 1, Measurement.pcs);
		_repo.Setup(x => x.GetById(It.IsAny<Guid>())).ReturnsAsync(product);

		var service = new ProductService(_uow.Object);

		await service.Rename(UserRole.Admin, Guid.NewGuid(), "new");

		Assert.Equal("new", product.Name);
	}

	[Fact]
	public async Task Rename_Invalid_Throws()
	{
		var product = new Product("old", 1, Measurement.pcs);
		_repo.Setup(x => x.GetById(It.IsAny<Guid>())).ReturnsAsync(product);

		var service = new ProductService(_uow.Object);

		await Assert.ThrowsAsync<ArgumentNullException>(() =>
			service.Rename(UserRole.Admin, Guid.NewGuid(), ""));
	}

	[Fact]
	public async Task ChangePrice_Success()
	{
		var product = new Product("p", 1, Measurement.pcs);
		_repo.Setup(x => x.GetById(It.IsAny<Guid>())).ReturnsAsync(product);

		var service = new ProductService(_uow.Object);

		await service.ChangePrice(UserRole.Admin, Guid.NewGuid(), 5);

		Assert.Equal(5, product.Price);
	}
}