using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Models;

public class Document
{
	private List<DocumentItem> _items = [];

	public Guid Id { get; private set; } = Guid.NewGuid();

	public DateTimeOffset Date { get; private set; } = DateTimeOffset.UtcNow;

	public DocumentType Type { get; private set; }

	public decimal TotalSum => _items.Sum(i => i.TotalSum);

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
			documentItem.AddQuantity(quantity);
			return;
		}

		var item = new DocumentItem(Id, product.Id, quantity, product.Price);

		_items.Add(item);
	}

	public void RemoveItem(Product product)
	{
		if (product is null) throw new ArgumentNullException(nameof(product));

		var documentItem = _items.SingleOrDefault(di => di.ProductId == product.Id);

		if (documentItem is not null)
			if (!_items.Remove(documentItem)) throw new NotFoundException(product.Name);
	}

	public void ClearItems()
	{
		_items.Clear();
	}
}