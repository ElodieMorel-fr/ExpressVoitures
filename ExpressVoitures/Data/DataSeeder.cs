using ExpressVoitures.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace ExpressVoitures.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext dbcontext, RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            if (!dbcontext.VehicleFiles.Any())
            {
                //Ajout des données issues du fichier excel fourni par Jacques
                AddVehicleFileInDbcontext(dbcontext, "Mazda", "Miata", "LE", "VF000000000000001", 2019, new DateOnly(2022, 1, 7), 1800, "Restauration complète", 7600, new DateOnly(2022, 4, 7), new DateOnly(2022, 4, 8));
                AddVehicleFileInDbcontext(dbcontext, "Jeep", "Liberty", "Sport", "VF000000000000002", 2007, new DateOnly(2022, 4, 2), 4500, "Roulements des roues avant", 350, new DateOnly(2022, 4, 7), new DateOnly(2022, 4, 9));
                AddVehicleFileInDbcontext(dbcontext, "Renault", "Scénic", "TCe", "VF000000000000003", 2007, new DateOnly(2022, 4, 4), 1800, "Radiateur, freins", 690, new DateOnly(2022, 4, 8), null);
                AddVehicleFileInDbcontext(dbcontext, "Ford", "Explorer", "XLT", "VF000000000000004", 2017, new DateOnly(2022, 4, 5), 24350, "Pneus, freins", 1100, new DateOnly(2022, 4, 9), null);
                AddVehicleFileInDbcontext(dbcontext, "Honda", "Civic", "LX", "VF000000000000005", 2008, new DateOnly(2022, 4, 6), 4000, "Climatisation, freins", 475, new DateOnly(2022, 4, 9), new DateOnly(2022, 4, 9));
                AddVehicleFileInDbcontext(dbcontext, "Volkswagen", "GTI", "S", "VF000000000000006", 2016, new DateOnly(2022, 4, 6), 15250, "Pneus", 440, new DateOnly(2022, 4, 10), new DateOnly(2022, 4, 12));
                AddVehicleFileInDbcontext(dbcontext, "Ford", "Edge", "SEL", "VF000000000000007", 2013, new DateOnly(2022, 4, 7), 10990, "Pneus, freins, climatisation", 950, new DateOnly(2022, 4, 11),new DateOnly(2022, 4, 12));

                await dbcontext.SaveChangesAsync();

            }

            if(!dbcontext.Listings.Any())
            {
                AddListingInDbcontext(dbcontext,"VF000000000000002", "/images/6b7df4bb-617a-4fc9-af8c-5091defeeb9b.jpg", "Envie d’air frais et de chemins oubliés ? Cette voiture vous y conduit sans hésiter");
                AddListingInDbcontext(dbcontext, "VF000000000000005", "/images/47737abd-46d9-4360-a6ba-23a0d45c950b.jpg", "");
                AddListingInDbcontext(dbcontext, "VF000000000000006", "/images/bfc9f2e5-afa0-41e0-826d-e2a5c0c48c6a.jpg", "Glissez‑vous derrière le volant de cette sportive au look affûté… sensations garanties. ");
                
                await dbcontext.SaveChangesAsync();
            }

            if(!dbcontext.Roles.Any())
            {
                var role = new IdentityRole() { Name = "Administrateur" };
                await roleManager.CreateAsync(role);

                var user = new ApplicationUser() { UserName = "jacques@email.fr"};
                IdentityResult result = await userManager.CreateAsync(user, "EV2026@Jacques");
                if(result.Succeeded)
                    await userManager.AddToRoleAsync(user, role.Name);                

            }

        }

        private static void AddVehicleFileInDbcontext(ApplicationDbContext dbcontext, string brandName, string modelName, string trimName, string vinCode, int year, DateOnly purchaseDate, decimal purchasePrice, string RepairDetails, decimal repairCost, DateOnly? saleAvailabilityDatee, DateOnly? saleDate)
  
        {
            //Création de la marque si besoin
            var brand = dbcontext.Brands.Local.FirstOrDefault(b => b.BrandName.ToUpper() == brandName.ToUpper());
               if (brand == null)
            {
                brand = new Brand { BrandName = brandName };
                dbcontext.Brands.Add(brand);          
                
            }

            //Création du modèle si besoin
            var model = dbcontext.Models.Local.FirstOrDefault(m => m.ModelName.ToUpper() == modelName.ToUpper() 
                                                             && m.Brand.BrandName.ToUpper() == brand.BrandName.ToUpper());
            if(model ==  null)
            {
                model = new Model { ModelName = modelName, Brand = brand };
                dbcontext.Models.Add(model);
                
            }

            //Création de la finition si besoin              
            var trim = dbcontext.Trims.Local.FirstOrDefault(t => t.TrimName.ToUpper() == trimName.ToUpper() 
                                                           && t.Model.ModelName.ToUpper() == model.ModelName.ToUpper()
                                                           && t.Model.Brand.BrandName.ToUpper() == model.Brand.BrandName.ToUpper());
             if(trim == null)
            {
                trim = new Trim { TrimName = trimName, Model = model };
                dbcontext.Trims.Add(trim);
                
            }

            //Création du véhicule si besoin
            var vehicle = dbcontext.Vehicles.Local.FirstOrDefault(v => v.VINCode.ToUpper() == vinCode.ToUpper());
            if(vehicle == null)
            {
                vehicle = new Vehicle { VINCode = vinCode, Year = year, Trim = trim };
                dbcontext.Vehicles.Add(vehicle);
                
            }
                
            //Création du dossier
            var vehicleFile = new VehicleFile { PurchaseDate = purchaseDate, PurchasePrice = purchasePrice, RepairDetails = RepairDetails, RepairCost = repairCost, SaleAvailabilityDate = saleAvailabilityDatee, SaleDate = saleDate, Vehicle = vehicle };
            dbcontext.VehicleFiles.Add(vehicleFile);
            

        }

        private static void AddListingInDbcontext(ApplicationDbContext dbcontext, string vinCode, string urlPhoto, string description)
        {
            VehicleFile? vehicleFile = dbcontext.VehicleFiles.SingleOrDefault(v => v.VINCode == vinCode);
            if(vehicleFile is not null)
            {
                Listing listing = new Listing() { VehicleFileID = vehicleFile.VehicleFileID, IsAvailable=true, Description = description, PhotoUrl = urlPhoto};
                dbcontext.Listings.Add(listing);

                //Pour que le véhicule apparaisse parmi les annonces disponibles à la vente
                vehicleFile.SaleDate = null;
                vehicleFile.SaleAvailabilityDate = null;
                dbcontext.VehicleFiles.Update(vehicleFile);
            }
        }

    }
}
