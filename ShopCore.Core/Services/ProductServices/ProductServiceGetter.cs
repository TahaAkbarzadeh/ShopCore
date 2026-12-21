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
    public class ProductServiceGetter : IProductServiceGetter
    {
        public IProductRepository _productRepository;
        public ProductServiceGetter(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<IEnumerable<ProductResponseDTO?>> GetAllProductService()
        {
            IEnumerable<Product> Products = await _productRepository.GetAllProductAsync();
            return Products.Select(ProductMapper.ProductToProductResponseDTO);
        }

        public async Task<ProductResponseDTO> GetProductBtIdAsyncService(Guid guid)
        {
            if(guid == Guid.Empty) 
            {
                throw new ArgumentException("Invalid product ID", nameof(guid));

            }

            Product? product = await _productRepository.GetProductByIdAsync(guid);
            if (product == null) 
            {
                throw new KeyNotFoundException(nameof(product));
            }
            return ProductMapper.ProductToProductResponseDTO(product);

        }

        public async Task<IEnumerable<ProductResponseDTO>> SearchByNameProductService(string productName)
        {
            IEnumerable<Product> products = new List<Product>();
            if (string.IsNullOrWhiteSpace(productName)) 
            {
                throw new ArgumentNullException(nameof(productName));
            }
           products = await _productRepository.GetProductByNameAsync(productName);
            return products.Select(ProductMapper.ProductToProductResponseDTO);
        }
    }
}
