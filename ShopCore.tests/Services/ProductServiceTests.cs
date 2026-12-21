using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using Moq;
using ShopCore.Core.DTO;
using ShopCore.Core.Entities;
using ShopCore.Core.RepositoryContracts;
using ShopCore.Core.ServiceContracts.ProductServices;
using ShopCore.Core.Services.CategoryServices;
using ShopCore.Core.Services.ProductServices;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Sdk;

namespace ShopCore.tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _repositoryMock;
        private readonly IProductServiceGetter _productServiceGetter;
        private readonly IProductServiceDeleter _productServiceDeleter;
        private readonly IProductServiceAdder _productServiceAdder;
        private readonly IProductServiceUpdater _productServiceUpdater; 
        public ProductServiceTests()
        {
            _repositoryMock = new Mock<IProductRepository>();
            _productServiceGetter = new ProductServiceGetter(_repositoryMock.Object);
            _productServiceDeleter = new ProductServiceDeleter(_repositoryMock.Object);
            _productServiceAdder = new ProductServiceAdder(_repositoryMock.Object);
            _productServiceUpdater = new ProductServiceUpdater(_repositoryMock.Object);
         }
        #region GetAllProductService Tests

        [Fact]
        public async Task GetAllProductService_ShouldReturnAllProducts() 
        {
            //Arrange
        
            IEnumerable<Product> products = new List<Product>() 
            {
                new Product
                {
                    ProductName = "Product",
                    ProductPrice = 150000,
                    ProductDescription = "jcjcjscchnc",
                    ProductId = Guid.NewGuid(),
                    StockQuantity = 1,
                },
                new Product
                {
                    ProductName = "Product1",
                    ProductPrice = 15560000,
                    ProductDescription = "mmd",
                    ProductId = Guid.NewGuid(),
                    StockQuantity = 1,
                },
                new Product
                {
                    ProductName = "Product2",
                    ProductPrice = 91500,
                    ProductDescription = "xa",
                    ProductId = Guid.NewGuid(),
                    StockQuantity = 1,
                },
            
            };
            
            _repositoryMock.Setup(temp => temp.GetAllProductAsync()).ReturnsAsync(products);
          

            //Act
            var result = await _productServiceGetter.GetAllProductService();
        
            //Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
        
        }
        [Fact]
        public async Task GetAllProductService_ShouldReturnEmptyList_WhenNoProducts()
        {
            //Arrange
            IEnumerable<Product> products = new List<Product>();
            _repositoryMock.Setup(temp => temp.GetAllProductAsync()).ReturnsAsync(products);

            //Act
            var result = await _productServiceGetter.GetAllProductService();

            //Assert
            Assert.Empty(result);
            Assert.NotNull(result);
            _repositoryMock.Verify(temp => temp.GetAllProductAsync(), Times.Once);
        
        }







        #endregion
        #region GetProductBtIdAsyncService
        [Fact]
        public async Task GetProductBtIdAsyncService_ShouldReturnProduct_WhenExicts() 
        {
            //Arrange
            Product product = new Product
            {
                ProductName = "Product",
                ProductPrice = 150000,
                ProductDescription = "jcjcjscchnc",
                ProductId = Guid.NewGuid(),
                StockQuantity = 1,
            };
            _repositoryMock.Setup(temp => temp.GetProductByIdAsync(product.ProductId)).ReturnsAsync(product);


            //Act
            var result = await _productServiceGetter.GetProductBtIdAsyncService(product.ProductId);
            //Assert
            Assert.NotNull(result);
            Assert.Equal(product.ProductId, result.ProductId);
            Assert.Equal(product.ProductName, result.ProductName);
            Assert.Equal(product.ProductPrice, result.ProductPrice);
            _repositoryMock.Verify(temp => temp.GetProductByIdAsync(product.ProductId),Times.Once);
            

        }
        [Fact]
        public async Task GetProductBtIdAsyncService_shouldThrowKeyNotFoundException_WhenProductIsNotFound() 
        {
            //Arrange
            _repositoryMock.Setup(temp => temp.GetProductByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Product?)null);

            //Act And Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _productServiceGetter.
            GetProductBtIdAsyncService(Guid.NewGuid()));
            _repositoryMock.Verify(temp => temp.GetProductByIdAsync(It.IsAny<Guid>()), Times.Once);
        }


        #endregion
        #region SearchByNameProductService

        [Fact]
        public async Task SearchByNameProductService_shouldThrowArgumentNullException_WhenArgumentIsNull() 
        {
            //Act And Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _productServiceGetter.SearchByNameProductService(null!));
        
        }
        [Fact]
        public async Task SearchByNameProductService_ShouldRetunAllProductMatched() 
        {
            //Arrange
            List<Product> products = new List<Product>()
            {
                new Product
                {
                    ProductName = "Product",
                    ProductPrice = 150000,
                    ProductDescription = "jcjcjscchnc",
                    ProductId = Guid.NewGuid(),
                    StockQuantity = 1,
                },
                new Product
                {
                    ProductName = "Product1",
                    ProductPrice = 15560000,
                    ProductDescription = "mmd",
                    ProductId = Guid.NewGuid(),
                    StockQuantity = 1,
                },
                new Product
                {
                    ProductName = "Product2",
                    ProductPrice = 91500,
                    ProductDescription = "xa",
                    ProductId = Guid.NewGuid(),
                    StockQuantity = 1,
                },

            };

            _repositoryMock.Setup(temp => temp.GetProductByNameAsync(It.IsAny<string>())).ReturnsAsync(products);
            //Act
            var result = await _productServiceGetter.SearchByNameProductService("s");
            //Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
            Assert.Contains(result, p => p.ProductName == "Product");
            Assert.Contains(result, p => p.ProductName == "Product1");
            Assert.Contains(result, p => p.ProductName == "Product2");
           
                
        }



        #endregion
        #region DeleteProductService
        [Fact]
        public async Task DeleteProductService_ShouldThrowArgumentNullException_WhenIdUsNull() 
        {
            //Act And Assert
            await Assert.ThrowsAsync<ArgumentNullException>(()=> _productServiceDeleter.DeleteProductService(Guid.Empty));

        }
        [Fact]
        public async Task DeleteProductService_ShouldReturnTrue() 
        {
            //Arrange
            _repositoryMock.Setup(temp => temp.DeleteProductByIdAsync(It.IsAny<Guid>())).ReturnsAsync(true);

            //Act 
            var result = await _productServiceDeleter.DeleteProductService(Guid.NewGuid());

            //Assert
            Assert.True(result);
            _repositoryMock.Verify(temp => temp.DeleteProductByIdAsync(It.IsAny<Guid>()),Times.Once);

        
        }



        #endregion
        #region AddProductService
        [Fact]
        public async Task AddProductService_ShouldThrowNullArgumentException_WhenArgumentIsNull() 
        {
             //Act And Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _productServiceAdder.AddProductService((ProductCreateDTO?)null!));
        }

        [Fact]
        public async Task AddProductService_SouldAddProduct() 
        {
            //Arrange
            ProductCreateDTO productCreateDTO = new ProductCreateDTO() ;
            _repositoryMock.Setup(temp => temp.AddProductAsync(It.IsAny<Product>())).ReturnsAsync(true);
            
            //Act
            var result = await _productServiceAdder.AddProductService(productCreateDTO);

            //Assert
            Assert.True(result);
            _repositoryMock.Verify(temp => temp.AddProductAsync(It.IsAny<Product>()),Times.Once);
        }


        #endregion
        #region UpdateProductService
        [Fact]
        public async Task UpdateProductService_ShouldThrowArgumentNullException_WhenArgumentIsNull() 
        {
            //Act And Assert
            await Assert.ThrowsAsync<ArgumentNullException>(()=> _productServiceUpdater.UpdateProductService(Guid.Empty,null!));
            await Assert.ThrowsAsync<ArgumentNullException>(()=> _productServiceUpdater.UpdateProductService(Guid.NewGuid(),null!));
        }
        [Fact]
        public async Task UpdateProductService_ShouldUpdateProduct()
        {
            // Arrange
            Guid productId = Guid.NewGuid();

            Product product = new Product()
            {
                ProductId = productId,
                ProductName = "Test",
                ProductDescription = "gcsk",
                ProductPrice = 454554,
                StockQuantity = 87
            };

            ProductUpdateDTO productUpdateDTO = new ProductUpdateDTO()
            {
                ProductName = "TestUpdated",
                ProductDescription = "gcsk Updates",
                ProductPrice = 45854544,
                StockQuantity = 888
            };

            _repositoryMock
                .Setup(temp => temp.GetProductByIdAsync(productId))
                .ReturnsAsync(product);

            // Act
            var result = await _productServiceUpdater.UpdateProductService(
                productId, productUpdateDTO);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(productUpdateDTO.ProductName, result.ProductName);
            Assert.Equal(productUpdateDTO.ProductDescription, result.ProductDescription);
            Assert.Equal(productUpdateDTO.ProductPrice, result.ProductPrice);
        }

        #endregion

    }
}
