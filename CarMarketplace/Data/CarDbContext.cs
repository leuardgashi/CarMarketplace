using System;
using System.Collections.Generic;
using CarMarketplace.Models;
using Microsoft.EntityFrameworkCore;

namespace CarMarketplace.Data;

public partial class CarDbContext : DbContext
{
    public CarDbContext()
    {
    }

    public CarDbContext(DbContextOptions<CarDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<BodyType> BodyTypes { get; set; }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<CarFeature> CarFeatures { get; set; }

    public virtual DbSet<CarFeatureValue> CarFeatureValues { get; set; }

    public virtual DbSet<CarImage> CarImages { get; set; }

    public virtual DbSet<CarListing> CarListings { get; set; }

    public virtual DbSet<CarStatus> CarStatuses { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Condition> Conditions { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Dealer> Dealers { get; set; }

    public virtual DbSet<Favorite> Favorites { get; set; }

    public virtual DbSet<FuelType> FuelTypes { get; set; }

    public virtual DbSet<Model> Models { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<TransmissionType> TransmissionTypes { get; set; }

    public virtual DbSet<User> Users { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Addresse__3214EC07641AB016");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.StreetAddress).HasMaxLength(255);

            entity.HasOne(d => d.City).WithMany(p => p.Addresses)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("FK__Addresses__CityI__2E1BDC42");
        });

        modelBuilder.Entity<BodyType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BodyType__3214EC07D5CAD4C9");

            entity.ToTable("BodyType");

            entity.HasIndex(e => e.Name, "UQ__BodyType__737584F6E7B1B2AC").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Brands__3214EC0777684330");

            entity.HasIndex(e => e.Name, "UQ__Brands__737584F68C094BCC").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BrandImage).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<CarFeature>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CarFeatu__3214EC07353CECAD");

            entity.HasIndex(e => e.Name, "UQ__CarFeatu__737584F605F60EA5").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<CarFeatureValue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CarFeatu__3214EC0757DA74DC");

            entity.HasIndex(e => new { e.CarId, e.FeatureId }, "UQ_Car_Feature").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Car).WithMany(p => p.CarFeatureValues)
                .HasForeignKey(d => d.CarId)
                .HasConstraintName("FK__CarFeatur__CarId__5DCAEF64");

            entity.HasOne(d => d.Feature).WithMany(p => p.CarFeatureValues)
                .HasForeignKey(d => d.FeatureId)
                .HasConstraintName("FK__CarFeatur__Featu__5EBF139D");
        });

        modelBuilder.Entity<CarImage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CarImage__3214EC0797613184");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.ImageUrl).HasMaxLength(255);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Car).WithMany(p => p.CarImages)
                .HasForeignKey(d => d.CarId)
                .HasConstraintName("FK__CarImages__CarId__619B8048");
        });

        modelBuilder.Entity<CarListing>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CarListi__3214EC0771997762");

            entity.HasIndex(e => e.Vin, "UQ__CarListi__C5DF234CA0619F9F").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Currency).HasMaxLength(10);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.EngineSize).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.FirstRegistrationDate).HasColumnType("datetime");
            entity.Property(e => e.MileageKm).HasColumnName("MileageKM");
            entity.Property(e => e.PowerHp).HasColumnName("PowerHP");
            entity.Property(e => e.Price).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.RegistrationExpiryDate).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(150);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.Vin)
                .HasMaxLength(50)
                .HasColumnName("VIN");

            entity.HasOne(d => d.Address).WithMany(p => p.CarListings)
                .HasForeignKey(d => d.AddressId)
                .HasConstraintName("FK__CarListin__Addre__5535A963");

            entity.HasOne(d => d.BodyType).WithMany(p => p.CarListings)
                .HasForeignKey(d => d.BodyTypeId)
                .HasConstraintName("FK__CarListin__BodyT__5165187F");

            entity.HasOne(d => d.Brand).WithMany(p => p.CarListings)
                .HasForeignKey(d => d.BrandId)
                .HasConstraintName("FK__CarListin__Brand__534D60F1");

            entity.HasOne(d => d.CarStatus).WithMany(p => p.CarListings)
                .HasForeignKey(d => d.CarStatusId)
                .HasConstraintName("FK__CarListin__CarSt__571DF1D5");

            entity.HasOne(d => d.Condition).WithMany(p => p.CarListings)
                .HasForeignKey(d => d.ConditionId)
                .HasConstraintName("FK__CarListin__Condi__52593CB8");

            entity.HasOne(d => d.Dealer).WithMany(p => p.CarListings)
                .HasForeignKey(d => d.DealerId)
                .HasConstraintName("FK__CarListin__Deale__5629CD9C");

            entity.HasOne(d => d.FuelType).WithMany(p => p.CarListings)
                .HasForeignKey(d => d.FuelTypeId)
                .HasConstraintName("FK__CarListin__FuelT__4F7CD00D");

            entity.HasOne(d => d.Model).WithMany(p => p.CarListings)
                .HasForeignKey(d => d.ModelId)
                .HasConstraintName("FK__CarListin__Model__5441852A");

            entity.HasOne(d => d.TransmissionType).WithMany(p => p.CarListings)
                .HasForeignKey(d => d.TransmissionTypeId)
                .HasConstraintName("FK__CarListin__Trans__5070F446");

            entity.HasOne(d => d.User).WithMany(p => p.CarListings)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CarListin__UserI__4E88ABD4");
        });

        modelBuilder.Entity<CarStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CarStatu__3214EC07AC4F2926");

            entity.ToTable("CarStatus");

            entity.HasIndex(e => e.Name, "UQ__CarStatu__737584F6194A9E3A").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cities__3214EC079488A5E5");

            entity.HasIndex(e => new { e.Name, e.CountryId }, "UQ_City_Country").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.Country).WithMany(p => p.Cities)
                .HasForeignKey(d => d.CountryId)
                .HasConstraintName("FK__Cities__CountryI__2B3F6F97");
        });

        modelBuilder.Entity<Condition>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Conditio__3214EC072A32636A");

            entity.HasIndex(e => e.Name, "UQ__Conditio__737584F6EB740E01").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Countrie__3214EC07DDD55F17");

            entity.HasIndex(e => e.Name, "UQ__Countrie__737584F676151D16").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Dealer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Dealers__3214EC078A47B476");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CompanyName).HasMaxLength(150);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.DealerImage).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.TaxId).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.Website).HasMaxLength(200);

            entity.HasOne(d => d.Address).WithMany(p => p.Dealers)
                .HasForeignKey(d => d.AddressId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Dealers__Address__35BCFE0A");

            entity.HasOne(d => d.User).WithMany(p => p.Dealers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Dealers__UserId__36B12243");
        });

        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Favorite__3214EC07616D30DD");

            entity.HasIndex(e => new { e.UserId, e.CarId }, "UQ_User_Car_Favorite").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Car).WithMany(p => p.Favorites)
                .HasForeignKey(d => d.CarId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Favorites__CarId__66603565");

            entity.HasOne(d => d.User).WithMany(p => p.Favorites)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Favorites__UserI__656C112C");
        });

        modelBuilder.Entity<FuelType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FuelType__3214EC07C241207B");

            entity.ToTable("FuelType");

            entity.HasIndex(e => e.Name, "UQ__FuelType__737584F6A9836B38").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Model>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Models__3214EC070AADA591");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.Brand).WithMany(p => p.Models)
                .HasForeignKey(d => d.BrandId)
                .HasConstraintName("FK__Models__BrandId__3C69FB99");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Reviews__3214EC07D745C691");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Comment).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Dealer).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.DealerId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Reviews__DealerI__6A30C649");

            entity.HasOne(d => d.User).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Reviews__UserId__693CA210");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Role__3214EC07FE78B2DF");

            entity.ToTable("Role");

            entity.HasIndex(e => e.Name, "UQ__Role__737584F6C77FBDD6").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<TransmissionType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Transmis__3214EC0774DBC129");

            entity.ToTable("TransmissionType");

            entity.HasIndex(e => e.Name, "UQ__Transmis__737584F639FE92E6").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07C882D2F8");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105341FD8990A").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.UserImage).HasMaxLength(255);

            entity.HasOne(d => d.Address).WithMany(p => p.Users)
                .HasForeignKey(d => d.AddressId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Users__AddressId__32E0915F");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Users__RoleId__31EC6D26");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
