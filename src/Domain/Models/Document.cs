using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Models;

public class Document
{
	private List<DocumentItem> _items = [];

	public Guid Id { get; private set; } = Guid.NewGuid();

	public DateTimeOffset Date { get; private set; } = DateTimeOffset.UtcNow;

	public DocumentType Type { get; private set; }

	public decimal TotalSum { get; private set; }

	public IReadOnlyList<DocumentItem> Items => _items;

	private Document() { }

	public Document(DocumentType type = default)
	{
		Type = type;
	}

	public void AddItem(Product product, decimal quantity)
	{
		if (product is null) throw new ArgumentNullException(nameof(product));
		if (quantity < 1) throw new ArgumentOutOfRangeException(nameof(quantity));

		var documentItem = _items.SingleOrDefault(di => di.ProductId == product.Id);
		if (documentItem is not null)
		{
			var oldSum = documentItem.TotalSum;
			documentItem.AddQuantity(quantity);
			TotalSum += (documentItem.TotalSum - oldSum);
			return;
		}

		var item = new DocumentItem(Id, product.Id, quantity, product.Price);

		_items.Add(item);
		TotalSum += item.TotalSum;
	}

	public void RemoveItem(Product product)
	{
		if (product is null) throw new ArgumentNullException(nameof(product));

		var documentItem = _items.SingleOrDefault(di => di.ProductId == product.Id);

		if (documentItem is not null)
		{
			if (!_items.Remove(documentItem))
			{
				throw new NotFoundException(product.Name);
			}
			TotalSum -= documentItem.TotalSum;
		}
	}

	public void ClearItems()
	{
		_items.Clear();
		TotalSum = 0;
	}
}