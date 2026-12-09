using ShopCore.Core.DTO;
using ShopCore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.Mapping
{
    public static class ProductMapper
    {
        public static Product ProductCreateDTOToProduct(ProductCreateDTO createDTO)
        {
            Product product = new Product();
            product.ProductName = createDTO.ProductName;
            product.ProductDescription = createDTO.ProductDescription;
            product.CategoryId = createDTO.CategoryId;
            product.StockQuantity = createDTO.StockQuantity;
            product.ProductPrice = createDTO.ProductPrice;
            product.ProductId = Guid.NewGuid();
            return product;
        }
        public static ProductResponseDTO ProductToProductResponseDTO(Product product) 
        {
            ProductResponseDTO productResponseDTO = new ProductResponseDTO();
            productResponseDTO.ProductName = product.ProductName;
            productResponseDTO.ProductDescription = product.ProductDescription;
            productResponseDTO.StockQuantity = product.StockQuantity;
            productResponseDTO.CategoryId = product.CategoryId;
            productResponseDTO.ProductPrice = product.ProductPrice;
            productResponseDTO.ProductId = product.ProductId;
            return productResponseDTO;
        }

        public static Product ProductUpdateDTOtoProduct(ProductUpdateDTO productUpdate) 
        { 
            if(productUpdate == null) 
            {
                throw new ArgumentNullException();
            }
            return new Product
            {
                ProductName = productUpdate.ProductName,
                ProductDescription = productUpdate.ProductDescription,
                CategoryId = productUpdate.CategoryId,
                ProductPrice = productUpdate.ProductPrice,
                StockQuantity = productUpdate.StockQuantity,
            };
        }
    }
}
