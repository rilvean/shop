using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.Models;

public class Shelf
{
	private decimal _quantity;

	public Guid Id { get; private set; } = Guid.NewGuid();

	public Address Address { get; private set; } = null!;

	public decimal Quantity
	{
		get => _quantity;
		private set
		{
			if (value < 0) throw new ArgumentOutOfRangeException(nameof(Quantity));
			_quantity = value;
		}
	}

	public Guid? ProductId { get; private set; }
	public Product? Product { get; private set; }

	private Shelf() { }

	public Shelf(Address address, Guid productId)
	{
		Address = address;
		ProductId = productId;
	}

	public Shelf(Address address, Guid productId, decimal quantity)
		: this(address, productId)
	{
		Quantity = quantity;
	}

	public void ChangeQuantity(decimal newQuantity)
	{
		Quantity = newQuantity;
	}

	public void ChangeProduct(Guid? newProductId)
	{
		if (newProductId is null && Quantity > 0)
			throw new DomainRuleException("Cannot remove product with non-zero quantity.");

		ProductId = newProductId;
	}

	public void ChangeAddress(Address newAddress)
	{
		Address = newAddress;
	}
}