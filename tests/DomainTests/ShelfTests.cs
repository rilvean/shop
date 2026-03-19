using Domain.Exceptions;
using Domain.Models;
using Domain.ValueObjects;

namespace DomainTests;

public class ShelfTests
{
	[Fact]
	public void Create_Valid()
	{
		var address = Address.From("4A-03-11");
		var shelf = new Shelf(address, Guid.NewGuid(), 5);

		Assert.Equal(address, shelf.Address);
		Assert.Equal(5, shelf.Quantity);
	}

	[Fact]
	public void Quantity_Negative_Throws()
	{
		var shelf = new Shelf(Address.From("4A-03-11"), Guid.NewGuid());

		Assert.Throws<ArgumentOutOfRangeException>(() =>
			shelf.ChangeQuantity(-1));
	}

	[Fact]
	public void ChangeQuantity_Works()
	{
		var shelf = new Shelf(Address.From("4A-03-11"), Guid.NewGuid(), 5);

		shelf.ChangeQuantity(10);

		Assert.Equal(10, shelf.Quantity);
	}

	[Fact]
	public void ChangeProduct_ToNull_WithQuantity_Throws()
	{
		var shelf = new Shelf(Address.From("4A-03-11"), Guid.NewGuid(), 5);

		Assert.Throws<DomainRuleException>(() =>
			shelf.ChangeProduct(null));
	}

	[Fact]
	public void ChangeProduct_ToNull_WithZeroQuantity_Works()
	{
		var shelf = new Shelf(Address.From("4A-03-11"), Guid.NewGuid(), 0);

		shelf.ChangeProduct(null);

		Assert.Null(shelf.ProductId);
	}

	[Fact]
	public void ChangeAddress_Works()
	{
		var shelf = new Shelf(Address.From("4A-03-11"), Guid.NewGuid());
		var newAddress = Address.From("1B-01-01");

		shelf.ChangeAddress(newAddress);

		Assert.Equal(newAddress, shelf.Address);
	}
}