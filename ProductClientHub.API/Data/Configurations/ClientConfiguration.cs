using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductClientHub.API.Models;

namespace ProductClientHub.API.Data.Configurations
{
    public class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.ToTable("Clients");

            builder.HasKey(client =>  client.Id);

            builder.Property(client => client.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(client => client.Email)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(client => client.CreatedAt)
                .IsRequired();

            builder.Property(client => client.UpdatedAt)
                .IsRequired();

            builder.HasIndex(client => client.Email)
                .IsUnique();

        }
    }
}
