using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
	public void Configure(EntityTypeBuilder<Document> builder)
	{
		builder.HasKey(x => x.Id);

		builder.Property(x => x.Date)
			.HasPrecision(0)
			.IsRequired();

		builder.Property(x => x.Type)
			.HasConversion<string>()
			.HasMaxLength(20)
			.IsRequired();

		builder.Property(x => x.TotalSum)
			.HasPrecision(11, 2)
			.IsRequired();

		builder.OwnsMany(d => d.Items, b =>
		{
			b.ToTable("DocumentItems");

			b.WithOwner().HasForeignKey(x => x.DocumentId);

			DocumentItemConfiguration.Configure(b);
		});

		builder.Navigation(x => x.Items)
			.AutoInclude()
			.HasField("_items")
			.UsePropertyAccessMode(PropertyAccessMode.Field);
	}
}