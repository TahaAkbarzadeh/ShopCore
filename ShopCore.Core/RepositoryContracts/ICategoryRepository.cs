using ShopCore.Core.Entities;

namespace ShopCore.Core.RepositoryContracts
{
    public interface ICategoryRepository
    {
        /// <summary>
        /// Getting All Categories From Database
        /// </summary>
        /// <returns>An Enumrable Type</returns>
        Task<IEnumerable<Category>> GetAllCategoryAsync();

        /// <summary>
        /// Delete Category From Data Base By id
        /// </summary>
        /// <param name="id">The Product Id that we Want Delete</param>
        /// <returns>if Deleting Is Successful will return true</returns>
        /// 
        Task<Category?> GetCategoryByIdAsync(int id);
        /// <summary>
        /// Delete category By id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> DeleteCategoryByIdAsync(int  id);

        /// <summary>
        /// It will Add Category to Database
        /// </summary>
        /// <param name="category">The Category That we Want to Add</param>
        /// <returns>If it adds it will returnTrue</returns>
        Task<bool> AddCategoryAsync(Category category);

        /// <summary>
        /// Update Category
        /// </summary>
        /// <param name="category">The New Product that we Want to Add</param>
        /// <returns>If Operation Gets Successful,It will Return True</returns>
        Task<bool> UpdateCategoryAsync(Category category);

    }
}
