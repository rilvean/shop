using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

class UserConfiguration : IEntityTypeConfiguration<User>
{
	public void Configure(EntityTypeBuilder<User> builder)
	{
		builder.HasKey(x => x.Id);

		builder.Property(x => x.Login)
			.HasMaxLength(20)
			.IsRequired()
			.UsePropertyAccessMode(PropertyAccessMode.Property);

		builder.Property(x => x.Password)
			.HasMaxLength(20)
			.IsRequired()
			.UsePropertyAccessMode(PropertyAccessMode.Property);

		builder.Property(x => x.Role)
			.HasConversion<string>()
			.HasMaxLength(20)
			.IsRequired();

		builder.HasIndex(x => x.Login).IsUnique();
		builder.HasIndex(x => x.Password).IsUnique();
	}
}