using App.Exceptions;
using App.Interfaces;
using App.Services;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Models;
using Domain.ValueObjects;
using Moq;

namespace AppTests;

public class ShelfServiceTests
{
	private readonly Mock<IUnitOfWork> _uow = new();
	private readonly Mock<IShelfRepository> _repo = new();

	public ShelfServiceTests()
	{
		_uow.SetupGet(x => x.ShelfRepository).Returns(_repo.Object);
		_uow.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync(1);
	}

	[Fact]
	public async Task Create_Success()
	{
		var service = new ShelfService(_uow.Object);

		var shelf = await service.Create(
			UserRole.Admin,
			Address.From("1A-01-01"),
			Guid.NewGuid(),
			10);

		Assert.Equal(10, shelf.Quantity);
	}

	[Fact]
	public async Task Create_NoAccess_Throws()
	{
		var service = new ShelfService(_uow.Object);

		await Assert.ThrowsAsync<AccessDeniedException>(() =>
			service.Create(UserRole.Seller, Address.From("1A-01-01"), Guid.NewGuid()));
	}

	[Fact]
	public async Task Delete_Success()
	{
		var shelf = new Shelf(Address.From("1A-01-01"), Guid.NewGuid(), 1);
		_repo.Setup(x => x.GetById(It.IsAny<Guid>())).ReturnsAsync(shelf);

		var service = new ShelfService(_uow.Object);

		await service.Delete(UserRole.Admin, Guid.NewGuid());

		_repo.Verify(x => x.Delete(shelf), Times.Once);
	}

	[Fact]
	public async Task Delete_NotFound_Throws()
	{
		_repo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync((Shelf)null!);

		var service = new ShelfService(_uow.Object);

		await Assert.ThrowsAsync<NotFoundException>(() =>
			service.Delete(UserRole.Admin, Guid.NewGuid()));
	}

	[Fact]
	public async Task ChangeQuantity_Success()
	{
		var shelf = new Shelf(Address.From("1A-01-01"), Guid.NewGuid(), 1);
		_repo.Setup(x => x.GetById(It.IsAny<Guid>())).ReturnsAsync(shelf);

		var service = new ShelfService(_uow.Object);

		await service.ChangeQuantity(UserRole.Admin, Guid.NewGuid(), 5);

		Assert.Equal(5, shelf.Quantity);
	}

	[Fact]
	public async Task ChangeProduct_Success()
	{
		var shelf = new Shelf(Address.From("1A-01-01"), Guid.NewGuid(), 1);
		_repo.Setup(x => x.GetById(It.IsAny<Guid>())).ReturnsAsync(shelf);

		var service = new ShelfService(_uow.Object);

		var newProductId = Guid.NewGuid();
		await service.ChangeProduct(UserRole.Admin, Guid.NewGuid(), newProductId);

		Assert.Equal(newProductId, shelf.ProductId);
	}

	[Fact]
	public async Task ChangeAddress_Success()
	{
		var shelf = new Shelf(Address.From("1A-01-01"), Guid.NewGuid(), 1);
		_repo.Setup(x => x.GetById(It.IsAny<Guid>())).ReturnsAsync(shelf);

		var service = new ShelfService(_uow.Object);

		var newAddress = Address.From("2B-02-02");
		await service.ChangeAddress(UserRole.Admin, Guid.NewGuid(), newAddress);

		Assert.Equal(newAddress, shelf.Address);
	}

	[Fact]
	public async Task ChangeAddress_NotFound_Throws()
	{
		_repo.Setup(x => x.GetById(It.IsAny<Guid>()))
			.ReturnsAsync((Shelf)null!);

		var service = new ShelfService(_uow.Object);

		await Assert.ThrowsAsync<NotFoundException>(() =>
			service.ChangeAddress(UserRole.Admin, Guid.NewGuid(), Address.From("1A-01-01")));
	}
}