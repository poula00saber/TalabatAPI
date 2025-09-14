using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Talabat.Core.Models;

namespace Talabat.Repository.Data
{
    public static class StoreContextSeed
    {

        public static async Task SeedAsync(StoreContext context)
        {

            if (!context.ProductBrands.Any())
            {

                var brandsData = File.ReadAllText("../Talabat.Repository/Data/Data Seeding/brands.json");

                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);

                if (brands is not null)
                {
                    foreach (var brand in brands)
                    {
                        await context.ProductBrands.AddAsync(brand);

                    }
                    await context.SaveChangesAsync();
                }
            }


            if (!context.ProductTypes.Any())
            {

                var typesData = File.ReadAllText("../Talabat.Repository/Data/Data Seeding/types.json");

                var types = JsonSerializer.Deserialize<List<ProductType>>(typesData);

                if (types is not null)
                {
                    foreach (var type in types)
                    {
                        await context.ProductTypes.AddAsync(type);

                    }
                    await context.SaveChangesAsync();
                }
            }





            if (!context.Products.Any())
            {

                var productData = File.ReadAllText("../Talabat.Repository/Data/Data Seeding/products.json");

                var products = JsonSerializer.Deserialize<List<Product>>(productData);

                if (products is not null)
                {
                    foreach (var product in products)
                    {
                        await context.Products.AddAsync(product);

                    }
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
