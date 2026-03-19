using Domain.Enums;
using Domain.Models;

namespace DomainTests;

public class ProductTests
{
	[Fact]
	public void Create_Valid()
	{
		var product = new Product("Test", 10, Measurement.kg);

		Assert.Equal("Test", product.Name);
		Assert.Equal(10, product.Price);
	}

	[Fact]
	public void Create_InvalidName_Throws()
	{
		Assert.Throws<ArgumentNullException>(() =>
			new Product("", 10, Measurement.pcs));
	}

	[Fact]
	public void Create_LongName_Throws()
	{
		var longName = new string('a', 101);

		Assert.Throws<ArgumentOutOfRangeException>(() =>
			new Product(longName, 10, Measurement.pcs));
	}

	[Fact]
	public void Create_NegativePrice_Throws()
	{
		Assert.Throws<ArgumentOutOfRangeException>(() =>
			new Product("Test", -1, Measurement.pcs));
	}

	[Fact]
	public void Rename_ChangesName()
	{
		var product = new Product("Test", 10, Measurement.pcs);

		product.Rename("New");

		Assert.Equal("New", product.Name);
	}

	[Fact]
	public void ChangePrice_ChangesPrice()
	{
		var product = new Product("Test", 10, Measurement.pcs);

		product.ChangePrice(20);

		Assert.Equal(20, product.Price);
	}
}