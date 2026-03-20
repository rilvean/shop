using Domain.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

class DocumentItemConfiguration
{
	public static void Configure(OwnedNavigationBuilder<Document, DocumentItem> builder)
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
	}
}