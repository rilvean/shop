using Domain.Models;

namespace DomainTests;

public class DocumentItemTests
{
	[Fact]
	public void Create_ValidData()
	{
		var item = new DocumentItem(Guid.NewGuid(), Guid.NewGuid(), 2, 10);

		Assert.Equal(2, item.Quantity);
		Assert.Equal(10, item.PriceAtMoment);
		Assert.Equal(20, item.TotalSum);
	}

	[Fact]
	public void AddQuantity_IncreasesQuantity()
	{
		var item = new DocumentItem(Guid.NewGuid(), Guid.NewGuid(), 2, 10);

		item.AddQuantity(3);

		Assert.Equal(5, item.Quantity);
	}

	[Fact]
	public void AddQuantity_Invalid_Throws()
	{
		var item = new DocumentItem(Guid.NewGuid(), Guid.NewGuid(), 2, 10);

		Assert.Throws<ArgumentOutOfRangeException>(() =>
			item.AddQuantity(0));
	}

	[Fact]
	public void Quantity_CannotBeNegative()
	{
		var item = new DocumentItem(Guid.NewGuid(), Guid.NewGuid(), 2, 10);

		Assert.Throws<ArgumentOutOfRangeException>(() =>
			item.AddQuantity(0));
	}

	[Fact]
	public void Price_CannotBeNegative()
	{
		var item = new DocumentItem(Guid.NewGuid(), Guid.NewGuid(), 2, 10);

		Assert.Throws<ArgumentOutOfRangeException>(() =>
			item.AddQuantity(0));
	}
}