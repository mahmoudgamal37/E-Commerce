using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.ProductModule;
using ECommerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Data.DataSeed
{
    public class DataInitializer : IDataInitializer
    {
        private readonly StoreDbContext _dbContext;

        public DataInitializer(StoreDbContext dbContext)
        {
            this._dbContext = dbContext;
        }
        public async Task InitializeAsync()
        {
            var hasProducts =await _dbContext.Products.AnyAsync();
            var hasBrands = await _dbContext.ProductBrands.AnyAsync();
            var hasTypes = await _dbContext.ProductTypes.AnyAsync();
            try
            {

                if (hasProducts && hasBrands && hasTypes) return;
                if (!hasBrands)
                {
                  await  SeedDataFromJson<ProductBrand, int>("brands.json", _dbContext.ProductBrands);
                }
                if (!hasTypes)
                {
                   await SeedDataFromJson<ProductType, int>("types.json", _dbContext.ProductTypes);
                }

                await _dbContext.SaveChangesAsync();

                if (!hasProducts)
                {
                   await SeedDataFromJson<Product, int>("products.json", _dbContext.Products);
                }
               await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Seeding Data Failed {ex}");
            }
        }

        private async Task SeedDataFromJson<T,TKey>(string FileName , DbSet<T> dbSet) where T : BaseEntity<TKey>
        {
            try
            {
                var path = @"..\ECommerce.Persistence\Data\DataSeed\JsonFiles\" + FileName;
                if (!File.Exists(path)) throw new FileNotFoundException($"File {FileName} doesn't exist");

                using var dataStream = File.OpenRead(path);

                var data =await JsonSerializer.DeserializeAsync<List<T>>(dataStream, new JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive = true
                });
                if (data is null) throw new ArgumentException("There Is No data");
                await dbSet.AddRangeAsync(data);


            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error While Reading JSON File {ex.Message}");
            }
        }
    }
}
