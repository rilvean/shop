using App.Enums;
using Domain.Models;

namespace App.Interfaces;

public interface IDocumentRepository
{
	Task<Document?> GetById(Guid id);

	Task<IReadOnlyList<Document>> GetAll();
	Task<IReadOnlyList<Document>> GetAllSorted(DocumentSortBy sortBy = default, bool descending = default);
	Task<IReadOnlyList<Document>> GetByDate(DateOnly date);

	IQueryable<Document> Query(bool tracking = default);

	Task Add(Document document);
	void Delete(Document document);
}