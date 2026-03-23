using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

class DocumentItemConfiguration : IEntityTypeConfiguration<DocumentItem>
{
	public void Configure(EntityTypeBuilder<DocumentItem> builder)
	{
		builder.HasKey(x => x.Id);

		builder.Property(x => x.Quantity)
			.HasPrecision(7, 3)
			.IsRequired();

		builder.Property(x => x.PriceAtMoment)
			.HasPrecision(11, 2)
			.IsRequired();

		builder.Property(x => x.TotalSum)
			.HasPrecision(11, 2)
			.IsRequired();

		builder.HasOne<Product>()
			.WithMany()
			.HasForeignKey(x => x.ProductId);

		builder.HasOne<Document>()
			.WithMany(d => d.Items)
			.HasForeignKey(i => i.DocumentId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}