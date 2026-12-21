using ShopCore.Core.DTO;
using ShopCore.Core.Entities;
using ShopCore.Core.Mapping;
using ShopCore.Core.RepositoryContracts;
using ShopCore.Core.ServiceContracts.ProductServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.Services.ProductServices
{
    public class ProductServiceUpdater : IProductServiceUpdater
    {
        private readonly IProductRepository _productRepository;

        public ProductServiceUpdater(IProductRepository productRepository) 
        {
            _productRepository = productRepository;
        }
        public async Task<ProductResponseDTO> UpdateProductService(Guid id, ProductUpdateDTO productUpdateDTO)
        {
            if(id == Guid.Empty) 
            {   
                throw new ArgumentNullException();
            }

          Product? product = await _productRepository.GetProductByIdAsync(id);
            if (product == null) 
            {
                throw new ArgumentNullException();
            }
            product.ProductName = productUpdateDTO.ProductName;
            product.ProductDescription = productUpdateDTO.ProductDescription;
            product.CategoryId = productUpdateDTO.CategoryId;
            product.ProductPrice = productUpdateDTO.ProductPrice;
            product.StockQuantity = productUpdateDTO.StockQuantity;
            await _productRepository.UpdateProductAsync(product);

            return ProductMapper.ProductToProductResponseDTO(product);
        }
    }
}
