using App.Interfaces;
using Infrastructure.Repositories;

namespace Infrastructure;

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
	private readonly AppDbContext _db = db ?? throw new ArgumentNullException(nameof(db));

	private UserRepository? _ur;
	private DocumentRepository? _dr;
	private ProductRepository? _pr;
	private ShelfRepository? _sr;

	public IUserRepository UserRepository => _ur ??= new UserRepository(db);
	public IDocumentRepository DocumentRepository => _dr ??= new DocumentRepository(db);
	public IProductRepository ProductRepository => _pr ??= new ProductRepository(db);
	public IShelfRepository ShelfRepository => _sr ??= new ShelfRepository(db);

	public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		return await _db.SaveChangesAsync(cancellationToken);
	}

	public async Task ExecuteInTransactionAsync(Func<Task> action)
	{
		await using var transaction = await _db.Database.BeginTransactionAsync();
		await action();
		await transaction.CommitAsync();
	}
}