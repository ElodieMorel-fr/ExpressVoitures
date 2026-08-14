using ExpressVoitures.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExpressVoitures.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Brand> Brands { get; set; }
        public DbSet<Model> Models { get; set; }
        public DbSet<Trim> Trims { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<VehicleFile> VehicleFiles { get; set; }
        public DbSet<Listing> Listings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //Entité gérant la finition des véhicules
            builder.Entity<Trim>()
                .HasKey(t => t.TrimID);

            builder.Entity<Trim>()
                .HasOne(t => t.Model)
                .WithMany(m => m.Trims)
                .HasForeignKey(t => t.ModelID);

            builder.Entity<Trim>()
                .Property(t => t.TrimName)
                .IsRequired()
                .HasMaxLength(200);


            //Entité gérant le modèle des véhicules
            builder.Entity<Model>()
                .HasKey(m => m.ModelID);

            builder.Entity<Model>()
                .HasOne(m => m.Brand)
                .WithMany(b => b.Models)
                .HasForeignKey(m => m.BrandID);

            builder.Entity<Model>()
                 .Property(m => m.ModelName)
                 .IsRequired()
                 .HasMaxLength(150);

            //Entité gérant la marque des véhicules
            builder.Entity<Brand>()
                .HasKey(b => b.BrandID);

            builder.Entity<Brand>()
                .Property(b => b.BrandName)
                .IsRequired()
                .HasMaxLength(100);


            //Entité gérant le vehicule
            builder.Entity<Vehicle>()
              .HasKey(v => v.VINCode);

            builder.Entity<Vehicle>()
               .Property(v => v.VINCode)
               .ValueGeneratedNever()
               .HasColumnType("varchar(17)");
               

            builder.Entity<Vehicle>()
                .HasOne(v => v.Trim)
                .WithMany(t => t.Vehicles)
                .HasForeignKey(v => v.TrimID);
                    

            //Entité gérant le dossier véhicule
            builder.Entity<VehicleFile>()
                .HasKey(vf => vf.VehicleFileID);

            builder.Entity<VehicleFile>()
                .HasOne(vf => vf.Vehicle)
                .WithOne(v => v.VehicleFile)
                .HasForeignKey<VehicleFile>(vf => vf.VINCode);

            builder.Entity<VehicleFile>()
                .Property(vf => vf.VINCode)
                .IsRequired()
                .HasMaxLength(17);

            builder.Entity<VehicleFile>()
                .Property(vf => vf.RepairDetails)
                .HasMaxLength(500);

            builder.Entity<VehicleFile>()
                .Property(vf => vf.PurchasePrice)
                .HasColumnType("decimal(18,2)");

            builder.Entity<VehicleFile>()
            .Property(vf => vf.RepairCost)
            .HasColumnType("decimal(18,2)");


            //Entité gérant l'annonce
            builder.Entity<Listing>()
                .HasKey(l => l.VehicleFileID);

            builder.Entity<Listing>()
                .Property(l => l.VehicleFileID)
                .ValueGeneratedNever();

            builder.Entity<Listing>()
                .HasOne(l => l.VehicleFile)
                .WithOne(vf => vf.Listing)
                .HasForeignKey<Listing>(l => l.VehicleFileID);

            builder.Entity<Listing>()
                .Property(l => l.Description)
                .HasMaxLength(2000);

            builder.Entity<Listing>()
                .Property(l => l.PhotoUrl)
                .HasMaxLength(256);


        }
    }
}
