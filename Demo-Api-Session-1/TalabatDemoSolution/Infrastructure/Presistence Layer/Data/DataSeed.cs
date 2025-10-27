using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Presistence_Layer.Data
{
    public class DataSeed(StoreDbContext _dbContext) : IDataSeed
    {
        public void SeedData()
        {
            try
            {

                //if there are any pending migrations, apply them on database
                if (_dbContext.Database.GetPendingMigrations().Any())
                {
                    _dbContext.Database.Migrate();
                }
                //Must begin seeding with ProductBrands or ProductTypes because Products has foreign keys to them
                if (!_dbContext.ProductBrands.Any())
                {

                    var productBrandData = File.ReadAllText("..\\Infrastructure\\Presistence Layer\\Data\\DataSeed\\brands.json");
                    //Convert json data to C# object by using Sel
                    var ProductBrands = JsonSerializer.Deserialize<List<ProductBrand>>(productBrandData);
                    if (ProductBrands is not null && ProductBrands.Any())
                    {
                        _dbContext.ProductBrands.AddRange(ProductBrands);

                    }
                }

                if (!_dbContext.ProductTypes.Any())
                {

                    var productTypeData = File.ReadAllText("..\\Infrastructure\\Presistence Layer\\Data\\DataSeed\\types.json");
                    //Convert json data to C# object by using Sel
                    var productType = JsonSerializer.Deserialize<List<ProductType>>(productTypeData);
                    if (productType is not null && productType.Any())
                    {
                        _dbContext.ProductTypes.AddRange(productType);

                    }
                }


                if (!_dbContext.Products.Any())
                {

                    var productsData = File.ReadAllText("..\\Infrastructure\\Presistence Layer\\Data\\DataSeed\\Products.json");
                    //Convert json data to C# object by using Sel
                    var products = JsonSerializer.Deserialize<List<Product>>(productsData);
                    if (products is not null && products.Any())
                    {
                        _dbContext.Products.AddRange(products);

                    }
                }

                _dbContext.SaveChanges();
            }
            catch (Exception ex)
            {

            }
        }
    }
}
