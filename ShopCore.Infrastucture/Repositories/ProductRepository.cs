using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using ShopCore.Core.Entities;
using ShopCore.Core.RepositoryContracts;
using ShopCore.Infrastucture.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Infrastucture.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public ProductRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AddProductAsync(Product product)
        {
            await _dbContext.Products.AddAsync(product);
            return await _dbContext.SaveChangesAsync() > 0;
                    
        }

        public async Task<bool> DeleteProductByIdAsync(Guid productId)
        {
            var Product =  await _dbContext.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
            if (Product == null) 
            {
               return false;
            }
            _dbContext.Remove(Product);
            return  await _dbContext.SaveChangesAsync() > 0;
         }

        public async Task<IEnumerable<Product>> GetAllProductAsync()
        {
            return await _dbContext.Products.Include(p => p.catagory).ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(Guid productId)
        {
            return await _dbContext.Products.AsNoTracking().FirstOrDefaultAsync(temp => temp.ProductId == productId);
        }

        public async Task<List<Product>> GetProductByNameAsync(string name)
        {
           return await _dbContext.Products.Where(p => p.ProductName.Contains(name)).ToListAsync();
        }        

        public async Task<Product?> UpdateProductAsync(Product product)
        {
            Product? Product = await _dbContext.Products.FirstOrDefaultAsync(p => p.ProductId == product.ProductId);
            if (Product == null) 
            {
                throw new InvalidOperationException();
            }
            Product.ProductName = product.ProductName;
            Product.ProductDescription = product.ProductDescription;
            Product.catagory = product.catagory;
            Product.CategoryId = product.CategoryId;
            Product.ProductPrice = product.ProductPrice;
            Product.StockQuantity = product.StockQuantity;

            await _dbContext.SaveChangesAsync();

            return Product;
        }

        
    }
}
