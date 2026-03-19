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
}