using App.Enums;
using App.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class DocumentRepository(AppDbContext db) : IDocumentRepository
{
	public async Task Add(Document document)
	{
		await db.Documents.AddAsync(document);
	}

	public void Delete(Document document)
	{
		db.Documents.Remove(document);
	}

	public async Task<IReadOnlyList<Document>> GetAll()
	{
		return await Query().ToListAsync();
	}

	public async Task<IReadOnlyList<Document>> GetAllSorted(DocumentSortBy sortBy = DocumentSortBy.Date, bool descending = false)
	{
		var query = Query();

		query = sortBy switch
		{
			DocumentSortBy.Date
				=> descending ? query.OrderByDescending(x => x.Date)
					: query.OrderBy(x => x.Date),

			DocumentSortBy.TotalSum
				=> descending ? query.OrderByDescending(x => x.TotalSum)
					: query.OrderBy(x => x.TotalSum),

			_ => query
		};

		return await query.ToListAsync();
	}

	public async Task<IReadOnlyList<Document>> GetByDate(DateOnly date)
	{
		var start = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
		var end = date.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

		return await db.Documents
			.Where(x => x.Date >= start && x.Date < end)
			.ToListAsync();
	}

	public async Task<Document?> GetById(Guid id)
	{
		return await db.Documents.SingleOrDefaultAsync(x => x.Id == id);
	}

	public IQueryable<Document> Query(bool tracking = false)
	{
		return tracking
			? db.Documents
			: db.Documents.AsNoTracking();
	}
}