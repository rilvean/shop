using App.Enums;
using Domain.Enums;
using Domain.Models;
using Infrastructure;
using Infrastructure.Repositories;

namespace InfrastructureTests;

public class DocumentRepositoryTests
{
	private readonly AppDbContext _db;
	private readonly DocumentRepository _repo;

	public DocumentRepositoryTests()
	{
		_db = DbContextFixture.CreateDbContext();
		_repo = new DocumentRepository(_db);
	}

	[Fact]
	public async Task Add_Should_Add_Document()
	{
		var doc = new Document(DocumentType.Sale);

		await _repo.Add(doc);
		await _db.SaveChangesAsync();

		var saved = await _repo.GetById(doc.Id);
		Assert.NotNull(saved);
		Assert.Equal(DocumentType.Sale, saved!.Type);
	}

	[Fact]
	public async Task Delete_Should_Remove_Document()
	{
		var doc = new Document(DocumentType.Delivery);
		await _repo.Add(doc);
		await _db.SaveChangesAsync();

		_repo.Delete(doc);
		await _db.SaveChangesAsync();

		var saved = await _repo.GetById(doc.Id);
		Assert.Null(saved);
	}

	[Fact]
	public async Task GetAll_Should_Return_All_Documents()
	{
		var doc1 = new Document(DocumentType.Sale);
		var doc2 = new Document(DocumentType.Delivery);

		await _repo.Add(doc1);
		await _repo.Add(doc2);
		await _db.SaveChangesAsync();

		var list = await _repo.GetAll();
		Assert.Equal(2, list.Count);
	}

	[Fact]
	public async Task GetAllSorted_Should_Sort_By_Date()
	{
		var doc1 = new Document(DocumentType.Sale);
		var doc2 = new Document(DocumentType.Delivery);
		await _repo.Add(doc1);
		await _repo.Add(doc2);
		await _db.SaveChangesAsync();

		var sortedAsc = await _repo.GetAllSorted(DocumentSortBy.Date);
		Assert.True(sortedAsc.First().Date <= sortedAsc.Last().Date);

		var sortedDesc = await _repo.GetAllSorted(DocumentSortBy.Date, true);
		Assert.True(sortedDesc.First().Date >= sortedDesc.Last().Date);
	}

	[Fact]
	public async Task GetByDate_Should_Filter_Correctly()
	{
		var today = DateOnly.FromDateTime(DateTime.UtcNow);
		var doc = new Document(DocumentType.Sale);
		await _repo.Add(doc);
		await _db.SaveChangesAsync();

		var result = await _repo.GetByDate(today);
		Assert.Contains(result, x => x.Id == doc.Id);
	}

	[Fact]
	public async Task GetById_Should_Return_Null_For_Missing()
	{
		var result = await _repo.GetById(Guid.NewGuid());
		Assert.Null(result);
	}
}