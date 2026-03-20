using Domain.Models;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

class ShelfConfiguration : IEntityTypeConfiguration<Shelf>
{
	public void Configure(EntityTypeBuilder<Shelf> builder)
	{
		builder.HasKey(x => x.Id);

		builder.Property(x => x.Quantity)
			.HasPrecision(7, 3);

		builder.Property(x => x.Address)
			.HasConversion(
				v => v.Value,
				v => Address.From(v)
			)
			.HasMaxLength(8)
			.IsRequired();

		builder.HasIndex(x => x.Address).IsUnique();

		builder.HasOne<Product>()
			.WithMany(p => p.Shelves)
			.HasForeignKey(s => s.ProductId)
			.OnDelete(DeleteBehavior.SetNull);
	}
}
