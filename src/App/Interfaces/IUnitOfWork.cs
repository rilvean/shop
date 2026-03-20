namespace App.Interfaces;

public interface IUnitOfWork
{
	IUserRepository UserRepository { get; }
	IDocumentRepository DocumentRepository { get; }
	IProductRepository ProductRepository { get; }
	IShelfRepository ShelfRepository { get; }

	Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
	Task ExecuteTransaction(Func<Task> action);
}