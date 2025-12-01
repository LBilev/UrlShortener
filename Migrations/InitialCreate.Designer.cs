using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using UrlShortener.Data;

#nullable disable

namespace UrlShortener.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("InitialCreate")]
partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "9.0.0");

        modelBuilder.Entity("UrlShortener.Data.UrlMapping", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            b.Property<string>("Code")
                .IsRequired()
                .HasColumnType("TEXT");

            b.Property<string>("OriginalUrl")
                .IsRequired()
                .HasColumnType("TEXT");

            b.HasKey("Id");

            b.ToTable("UrlMappings");
        });
    }
}
