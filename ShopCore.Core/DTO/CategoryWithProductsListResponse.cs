using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.DTO
{
    public class CategoryWithProductsListResponse
    {
        public string CategoryName { get; set; }
        public string CategoryDescription { get; set; }
        public List<ProductResponseDTO> Products { get; set; } = new();
    }
}
