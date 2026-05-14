using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MasterFloorApi;

public partial class MasterFloorTkContext : DbContext
{
    public MasterFloorTkContext()
    {
    }

    public MasterFloorTkContext(DbContextOptions<MasterFloorTkContext> options)
        : base(options)
    {
    }

    public virtual DbSet<MaterialType> MaterialTypes { get; set; }

    public virtual DbSet<Partner> Partners { get; set; }

    public virtual DbSet<PartnerProduct> PartnerProducts { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductMaterialType> ProductMaterialTypes { get; set; }

    public virtual DbSet<ProductType> ProductTypes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=master_floor_tk;Username=postgres;Password=root");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MaterialType>(entity =>
        {
            entity.HasKey(e => e.IdMaterialType).HasName("Material_types_pkey");

            entity.ToTable("Material_types");

            entity.Property(e => e.IdMaterialType)
                .HasDefaultValueSql("nextval('\"Material_types_id_material_seq\"'::regclass)")
                .HasColumnName("id_material_type");
            entity.Property(e => e.PercentageOfDefectiveMaterial).HasColumnName("percentage_of_defective_material");
            entity.Property(e => e.TypeOfMaterial)
                .HasMaxLength(75)
                .HasColumnName("type_of_material");
        });

        modelBuilder.Entity<Partner>(entity =>
        {
            entity.HasKey(e => e.IdPartner).HasName("Partners_pkey");

            entity.Property(e => e.IdPartner).HasColumnName("id_partner");
            entity.Property(e => e.City)
                .HasMaxLength(100)
                .HasColumnName("city");
            entity.Property(e => e.Director)
                .HasMaxLength(150)
                .HasColumnName("director");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.HouseNumber).HasColumnName("house_number");
            entity.Property(e => e.Index).HasColumnName("index");
            entity.Property(e => e.NameOfPartner)
                .HasMaxLength(100)
                .HasColumnName("name_of_partner");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.Region)
                .HasMaxLength(100)
                .HasColumnName("region");
            entity.Property(e => e.Street)
                .HasMaxLength(100)
                .HasColumnName("street");
            entity.Property(e => e.Telephone)
                .HasMaxLength(30)
                .HasColumnName("telephone");
            entity.Property(e => e.Tin)
                .HasMaxLength(15)
                .HasColumnName("tin");
            entity.Property(e => e.TypeOfPartner)
                .HasMaxLength(10)
                .HasColumnName("type_of_partner");
        });

        modelBuilder.Entity<PartnerProduct>(entity =>
        {
            entity.HasKey(e => e.IdPartner).HasName("Partner_products_pkey");

            entity.ToTable("Partner_products");

            entity.Property(e => e.IdPartner).HasColumnName("id_partner");
            entity.Property(e => e.NameOfPartnerFk).HasColumnName("name_of_partner_FK");
            entity.Property(e => e.ProductFk).HasColumnName("product_FK");
            entity.Property(e => e.ProductQuantity).HasColumnName("product_quantity");
            entity.Property(e => e.SaleDate).HasColumnName("sale_date");

            entity.HasOne(d => d.NameOfPartnerFkNavigation).WithMany(p => p.PartnerProducts)
                .HasForeignKey(d => d.NameOfPartnerFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Partner_products_name_of_partner_FK_fkey");

            entity.HasOne(d => d.ProductFkNavigation).WithMany(p => p.PartnerProducts)
                .HasForeignKey(d => d.ProductFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Partner_products_product_FK_fkey");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.IdProduct).HasName("Import_products_pkey");

            entity.Property(e => e.IdProduct)
                .HasDefaultValueSql("nextval('\"Import_products_id_import_product_seq\"'::regclass)")
                .HasColumnName("id_product");
            entity.Property(e => e.Article)
                .HasMaxLength(15)
                .HasColumnName("article");
            entity.Property(e => e.MinimumCostForPartner)
                .HasColumnType("money")
                .HasColumnName("minimum_cost_for_partner");
            entity.Property(e => e.NameOfProduct)
                .HasMaxLength(150)
                .HasColumnName("name_of_product");
            entity.Property(e => e.TypeOfProductFk).HasColumnName("type_of_product_FK");

            entity.HasOne(d => d.TypeOfProductFkNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.TypeOfProductFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Import_products_type_of_product_FK_fkey");
        });

        modelBuilder.Entity<ProductMaterialType>(entity =>
        {
            entity.HasKey(e => e.IdProductMaterialType).HasName("Product_material_types_pkey");

            entity.ToTable("Product_material_types");

            entity.Property(e => e.IdProductMaterialType).HasColumnName("id_product_material_type");
            entity.Property(e => e.MaterialTypeFk).HasColumnName("material_type_FK");
            entity.Property(e => e.ProductFk).HasColumnName("product_FK");

            entity.HasOne(d => d.MaterialTypeFkNavigation).WithMany(p => p.ProductMaterialTypes)
                .HasForeignKey(d => d.MaterialTypeFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Product_material_types_material_type_FK_fkey");

            entity.HasOne(d => d.ProductFkNavigation).WithMany(p => p.ProductMaterialTypes)
                .HasForeignKey(d => d.ProductFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Product_material_types_product_FK_fkey");
        });

        modelBuilder.Entity<ProductType>(entity =>
        {
            entity.HasKey(e => e.IdProductType).HasName("Product_types_pkey");

            entity.ToTable("Product_types");

            entity.Property(e => e.IdProductType).HasColumnName("id_product_type");
            entity.Property(e => e.ProductTypeCoefficient).HasColumnName("product_type_coefficient");
            entity.Property(e => e.TypeOfProduct)
                .HasMaxLength(150)
                .HasColumnName("type_of_product");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
