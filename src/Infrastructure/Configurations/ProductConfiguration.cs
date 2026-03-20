using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

class ProductConfiguration : IEntityTypeConfiguration<Product>
{
	public void Configure(EntityTypeBuilder<Product> builder)
	{
		builder.HasKey(x => x.Id);

		builder.Property(x => x.Name)
			.HasMaxLength(100)
			.IsRequired();

		builder.Property(x => x.Price)
			.HasPrecision(11, 2)
			.IsRequired();

		builder.Property(x => x.Measurement)
			.HasConversion<string>()
			.HasMaxLength(10)
			.IsRequired();

		builder.Property<DateTimeOffset>("CreatedAt")
			.HasPrecision(0)
			.IsRequired();

		builder.Property<DateTimeOffset>("UpdatedAt")
			.HasPrecision(0)
			.IsRequired();

		builder.Ignore(x => x.Stock);

		builder.HasIndex(x => x.Name).IsUnique();

		builder.Navigation(x => x.Shelves)
			.AutoInclude()
			.HasField("_shelves")
			.UsePropertyAccessMode(PropertyAccessMode.Field);
	}
}
