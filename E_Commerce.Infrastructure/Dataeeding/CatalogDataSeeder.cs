using E_Commerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using E_Commerce.Domain.Common;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using E_Commerce.Domain.Entities.Products;

namespace E_Commerce.Infrastructure.Dataeeding
{
    internal class CatalogDataSeeder(StoreDbContext dbContext, ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var PendingMigrations = await dbContext.Database.GetPendingMigrationsAsync(ct);
                if (PendingMigrations.Any())
                    await dbContext.Database.MigrateAsync(ct);

                // Seed Data
                // F:\Route\Backend\Eng Aliaa Tarek\09 .net Core API\Api_E_Commerce\E_Commerce\E_Commerce.API\bin\Debug\net8.0\DataSeed
                var SeedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeed");

                await SeedIfEmptyAsync<ProductBrand, int>(SeedRoot, "brands.json", ct);
                await SeedIfEmptyAsync<ProductType, int>(SeedRoot, "types.json", ct);
                await SeedIfEmptyAsync<Product, int>(SeedRoot, "products.json", ct);

                int result = await dbContext.SaveChangesAsync(ct);
                if (result > 0)
                    logger.LogInformation($"{result} Rows added");
                else
                    logger.LogInformation("Database already seeded");

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while migrating or seeding the database.");
                throw;
            }

        }

        private async Task SeedIfEmptyAsync<T, TKey>(string rootPath, string fileName, CancellationToken ct) where T : BaseEntity<TKey>
        {
            if (await dbContext.Set<T>().AnyAsync()) 
            {
                logger.LogInformation("Table already has data");
                return;
            };

            var filePath = Path.Combine(rootPath, fileName);
            if (!File.Exists(filePath)) 
            {
                logger.LogWarning($"File {fileName} not found");
                return;
            }

            using var fileStream = File.OpenRead(filePath);

            var jsonOptions = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
            };
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream, jsonOptions, ct);
            
            if(items?.Any() ?? false)
            {
                dbContext.Set<T>().AddRange(items);
            }


        }  
    }
}
