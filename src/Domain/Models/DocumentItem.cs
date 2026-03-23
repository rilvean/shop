namespace Domain.Models;

public class DocumentItem
{
	private decimal _quantity;
	private decimal _priceAtMoment;

	public Guid Id { get; private set; } = Guid.NewGuid();

	public Guid DocumentId { get; private set; }

	public Guid ProductId { get; private set; }

	public decimal Quantity
	{
		get => _quantity;
		private set
		{
			if (value < 0) throw new ArgumentOutOfRangeException(nameof(Quantity));
			_quantity = value;
		}
	}

	public decimal PriceAtMoment
	{
		get => _priceAtMoment;
		private set
		{
			if (value < 0) throw new ArgumentOutOfRangeException(nameof(PriceAtMoment));
			_priceAtMoment = value;
		}
	}

	public decimal TotalSum { get; private set; }

	private DocumentItem() { }

	public DocumentItem(Guid documentId, Guid productId, decimal quantity, decimal priceAtMoment)
	{
		DocumentId = documentId;
		ProductId = productId;
		Quantity = quantity;
		PriceAtMoment = priceAtMoment;
		TotalSum = Quantity * PriceAtMoment;
	}

	public void AddQuantity(decimal quantity)
	{
		if (quantity < 1) throw new ArgumentOutOfRangeException(nameof(quantity));

		Quantity += quantity;
		TotalSum = Quantity * PriceAtMoment;
	}
}