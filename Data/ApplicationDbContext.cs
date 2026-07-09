using FoodManager.Server.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FoodManager.Server.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Dish> Dishes => Set<Dish>();
        public DbSet<DishAllergens> DishAllergens => Set<DishAllergens>();
        public DbSet<DishDietaryRestrictions> DishDietaryRestrictions => Set<DishDietaryRestrictions>();
        public DbSet<DishIntolerances> DishIntolerances => Set<DishIntolerances>();
        public DbSet<DishFeatures> DishFeatures => Set<DishFeatures>();
        public DbSet<DishDiets> DishDiets => Set<DishDiets>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Каждая таблица-ярлык связана с блюдом один-к-одному через FoodId.
            // FoodId получает уникальный индекс; при удалении блюда строки удаляются каскадно.
            builder.Entity<Dish>(entity =>
            {
                entity.HasOne(d => d.Allergens)
                    .WithOne(t => t.Dish)
                    .HasForeignKey<DishAllergens>(t => t.FoodId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.DietaryRestrictions)
                    .WithOne(t => t.Dish)
                    .HasForeignKey<DishDietaryRestrictions>(t => t.FoodId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Intolerances)
                    .WithOne(t => t.Dish)
                    .HasForeignKey<DishIntolerances>(t => t.FoodId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Features)
                    .WithOne(t => t.Dish)
                    .HasForeignKey<DishFeatures>(t => t.FoodId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Diets)
                    .WithOne(t => t.Dish)
                    .HasForeignKey<DishDiets>(t => t.FoodId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
