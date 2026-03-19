using App.Enums;
using Domain.Models;

namespace App.Interfaces;

public interface IDocumentRepository
{
	Task<Document?> GetById(Guid id);

	Task<IReadOnlyList<Document>> GetAll();
	Task<IReadOnlyList<Document>> GetAllSorted(DocumentSortBy sortBy, bool descending);
	Task<IReadOnlyList<Document>> GetByDate(DateOnly date);

	IQueryable<Document> Query();

	Task Add(Document document);
	void Delete(Document document);
}