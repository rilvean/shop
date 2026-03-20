using Domain.Enums;
using Domain.Models;

namespace DomainTests;

public class DocumentTests
{
	[Fact]
	public void Create_Document_DefaultType()
	{
		var doc = new Document();

		Assert.Equal(DocumentType.Sale, doc.Type);
		Assert.Empty(doc.Items);
		Assert.Equal(0, doc.TotalSum);
	}

	[Fact]
	public void AddItem_NewProduct_AddsItem()
	{
		var doc = new Document();
		var product = new Product("Test", 10, Measurement.pcs);

		doc.AddItem(product, 2);

		Assert.Single(doc.Items);
		Assert.Equal(20, doc.TotalSum);
	}

	[Fact]
	public void AddItem_SameProduct_IncreasesQuantity()
	{
		var doc = new Document();
		var product = new Product("Test", 10, Measurement.pcs);

		doc.AddItem(product, 2);
		doc.AddItem(product, 3);

		Assert.Single(doc.Items);
		Assert.Equal(5, doc.Items.First().Quantity);
	}

	[Fact]
	public void AddItem_NullProduct_Throws()
	{
		var doc = new Document();

		Assert.Throws<ArgumentNullException>(() =>
			doc.AddItem(null!, 1));
	}

	[Fact]
	public void AddItem_InvalidQuantity_Throws()
	{
		var doc = new Document();
		var product = new Product("Test", 10, Measurement.pcs);

		Assert.Throws<ArgumentOutOfRangeException>(() =>
			doc.AddItem(product, 0));
	}

	[Fact]
	public void RemoveItem_RemovesItem()
	{
		var doc = new Document();
		var product = new Product("Test", 10, Measurement.pcs);

		doc.AddItem(product, 1);
		doc.RemoveItem(product);

		Assert.Empty(doc.Items);
	}

	[Fact]
	public void RemoveItem_Null_Throws()
	{
		var doc = new Document();

		Assert.Throws<ArgumentNullException>(() =>
			doc.RemoveItem(null!));
	}

	[Fact]
	public void ClearItems_RemovesAll()
	{
		var doc = new Document();
		var product = new Product("Test", 10, Measurement.pcs);

		doc.AddItem(product, 2);
		doc.ClearItems();

		Assert.Empty(doc.Items);
	}

	[Fact]
	public void AddItem_SameProduct_IncreasesQuantityAndTotalSum()
	{
		var doc = new Document();
		var product = new Product("Test", 10, Measurement.pcs);

		doc.AddItem(product, 2);
		doc.AddItem(product, 3);

		Assert.Single(doc.Items);
		Assert.Equal(5, doc.Items.First().Quantity);
		Assert.Equal(50, doc.TotalSum);
	}

	[Fact]
	public void RemoveItem_DecreasesTotalSum()
	{
		var doc = new Document();
		var product1 = new Product("Product1", 10, Measurement.pcs);
		var product2 = new Product("Product2", 5, Measurement.pcs);

		doc.AddItem(product1, 2);
		doc.AddItem(product2, 3);

		doc.RemoveItem(product1);
		Assert.Single(doc.Items);
		Assert.Equal(15, doc.TotalSum);

		doc.RemoveItem(product2);
		Assert.Empty(doc.Items);
		Assert.Equal(0, doc.TotalSum);
	}

	[Fact]
	public void ClearItems_SetsTotalSumToZero()
	{
		var doc = new Document();
		var product1 = new Product("Product1", 10, Measurement.pcs);
		var product2 = new Product("Product2", 5, Measurement.pcs);

		doc.AddItem(product1, 2);
		doc.AddItem(product2, 3);

		doc.ClearItems();

		Assert.Empty(doc.Items);
		Assert.Equal(0, doc.TotalSum);
	}

	[Fact]
	public void AddMultipleProducts_CalculatesTotalSumCorrectly()
	{
		var doc = new Document();
		var product1 = new Product("Product1", 12.5m, Measurement.kg);
		var product2 = new Product("Product2", 7.3m, Measurement.l);

		doc.AddItem(product1, 2);
		doc.AddItem(product2, 3);

		Assert.Equal(46.9m, doc.TotalSum);
	}
}