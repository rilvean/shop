using Domain.Exceptions;

namespace Domain.Models;

public class Shelf
{
	private int _address;
	private decimal _quantity;

	public Guid Id { get; private set; } = Guid.NewGuid();

	public int Address
	{
		get => _address;
		private set
		{
			if (value < 0) throw new ArgumentOutOfRangeException(nameof(Address));
			_address = value;
		}
	}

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

	public Shelf(int address, Guid productId)
	{
		Address = address;
		ProductId = productId;
	}

	public Shelf(int address, Guid productId, decimal quantity)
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

	public void ChangeAddress(int newAddress)
	{
		Address = newAddress;
	}
}