using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Models;

public class Product : IAuditable
{
	private const int NAME_MAX_LENGTH = 100;

	private string _name = null!;
	private decimal _price;

	private List<Shelf> _shelves = [];

	public Guid Id { get; private set; } = Guid.NewGuid();

	public string Name
	{
		get => _name;
		private set
		{
			if (string.IsNullOrWhiteSpace(value)) throw new ArgumentNullException(nameof(Name));
			if (value.Length > NAME_MAX_LENGTH) throw new ArgumentOutOfRangeException(nameof(Name));
			_name = value;
		}
	}

	public decimal Price
	{
		get => _price;
		private set
		{
			if (value < 0) throw new ArgumentOutOfRangeException(nameof(Price));
			_price = value;
		}
	}

	public Measurement Measurement { get; private set; }

	public decimal Stock => _shelves.Sum(s => s.Quantity);

	public IReadOnlyCollection<Shelf> Shelves => _shelves;

	private Product() { }

	public Product(string name, decimal price, Measurement measurement)
	{
		Name = name;
		Price = price;
		Measurement = measurement;
	}

	public void Rename(string newName)
	{
		Name = newName;
	}

	public void ChangePrice(decimal newPrice)
	{
		Price = newPrice;
	}
}