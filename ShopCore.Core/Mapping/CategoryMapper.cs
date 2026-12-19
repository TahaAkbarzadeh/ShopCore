using ShopCore.Core.DTO;
using ShopCore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.Mapping
{
    public static class CategoryMapper
    {
        public static Category AddCategoryToCategory(AddCategoryDTO AddCategoryDTO) 
        {
            return new Category()
            {
                CategoryName = AddCategoryDTO.CategoryName,
                CategoryDescription = AddCategoryDTO.CategoryDescription,
            };
        }

        public static CategoryResponseDTO CategoryToCategoryResponseDTO(Category category) 
        {
            return new CategoryResponseDTO()
            {
                CategoryName = category.CategoryName,
                CategoryDescription = category.CategoryDescription,
                CategoryId = category.CategoryId,
            };
        }
    }
}
