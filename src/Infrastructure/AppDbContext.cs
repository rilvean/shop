using Domain.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
	public DbSet<User> Users => Set<User>();
	public DbSet<Product> Products => Set<Product>();
	public DbSet<Document> Documents => Set<Document>();
	public DbSet<Shelf> Shelves => Set<Shelf>();
	public DbSet<DocumentItem> DocumentItems => Set<DocumentItem>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
	}

	public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		UpdateShadowProperties();
		return base.SaveChangesAsync(cancellationToken);
	}

	private void UpdateShadowProperties()
	{
		var entries = ChangeTracker.Entries<IAuditable>()
			.Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

		foreach (var e in entries)
		{
			var now = DateTimeOffset.UtcNow;

			if (e.State == EntityState.Added)
			{
				e.Property("CreatedAt").CurrentValue = now;
			}

			e.Property("UpdatedAt").CurrentValue = now;
		}
	}
}
