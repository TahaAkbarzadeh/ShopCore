using Microsoft.EntityFrameworkCore;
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
    public class CategoryRepositiry : ICategoryRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public CategoryRepositiry(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AddCategoryAsync(Category category)
        {
            ArgumentNullException.ThrowIfNull(category);

            await _dbContext.Categories.AddAsync(category);
            return await _dbContext.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteCategoryByIdAsync(int id)
        {
            if(id <= 0 ) 
            {
                throw new ArgumentOutOfRangeException();
            }
            Category? category = await _dbContext.Categories.FirstOrDefaultAsync(temp => temp.CategoryId == id);
            if(category is null) return false;
            
            _dbContext.Categories.Remove(category);
            return await _dbContext.SaveChangesAsync() > 0;
            
        }

        public async Task<IEnumerable<Category>> GetAllCategoryAsync()
        {
            IEnumerable<Category> categories = await _dbContext.Categories.AsNoTracking().ToListAsync();
            return categories;
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
            Category? category = await _dbContext.Categories.AsNoTracking().FirstOrDefaultAsync(_ => _.CategoryId == id);
            return category;
        }

        public async Task<bool> UpdateCategoryAsync(Category category)
        {
            ArgumentNullException.ThrowIfNull(category);

            if (category.CategoryId <= 0)
                throw new ArgumentOutOfRangeException(nameof(category.CategoryId));

            Category? updateCategory = await _dbContext.Categories.FirstOrDefaultAsync(_ => _.CategoryId == category.CategoryId);
            if(updateCategory is null) return false;
            updateCategory.CategoryName = category.CategoryName;
            updateCategory.CategoryDescription = category.CategoryDescription;
            return await _dbContext.SaveChangesAsync() > 0;

        }
    }
}
