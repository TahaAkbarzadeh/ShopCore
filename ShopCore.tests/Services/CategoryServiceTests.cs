using Moq;
using ShopCore.Core.DTO;
using ShopCore.Core.Entities;
using ShopCore.Core.RepositoryContracts;
using ShopCore.Core.ServiceContracts.CategoryService;
using ShopCore.Core.Services;
using ShopCore.Core.Services.CategoryServices;


namespace ShopCore.tests.Services
{
    public class CategoryServiceTests
    {
        private readonly Mock<ICategoryRepository> _mockRepository;
        private readonly ICategoryServiceGetter _categoryServiceGetter;
        private readonly ICategoryServiceAdder _categoryServiceAdder;
        private readonly ICategoryServiceDeleter _categoryServiceDeleter;
        private readonly ICategoryServiceUpdater _categoryServiceUpdater;
        public CategoryServiceTests()
        {
            _mockRepository = new Mock<ICategoryRepository>();
            _categoryServiceGetter = new CategoryServiceGetter(_mockRepository.Object);
            _categoryServiceAdder = new CategoryServiceAdder(_mockRepository.Object);
            _categoryServiceDeleter = new CategoryServiceDeleter(_mockRepository.Object);
            _categoryServiceUpdater = new CategoryServiceUpdater(_mockRepository.Object);
        }
        #region CategoryServiceGetter

        [Fact]
        public async Task CategoryServiceGetter_WhenCategoryExists_ReturnCategory()
        {
            //Arrange
            int Id = 1;
            var category = new Category()
            {
                CategoryId = 1,
                CategoryName = "Laptops",
                CategoryDescription = "jchchjc"
            };
            _mockRepository.Setup(repo => repo.GetCategoryByIdAsync(Id)).ReturnsAsync(category);

            //Act 
            var result = await _categoryServiceGetter.GetCategoryByIdAsync(Id);

            //Assert 
            Assert.NotNull(result);
            Assert.Equal("Laptops",result.CategoryName);


        }

        [Fact]
        public async Task CategoryServiceGetter_WhenCategoryDoesNotExist_ReturnNull()
        {
            // Arrange
            int id = 1;

            _mockRepository
                .Setup(repo => repo.GetCategoryByIdAsync(id))
                .ReturnsAsync((Category?)null);

            // Act
            var result = await _categoryServiceGetter.GetCategoryByIdAsync(id);

            // Assert
            Assert.Null(result);

            _mockRepository.Verify(
                repo => repo.GetCategoryByIdAsync(id),
                Times.Once
            );
        }
        [Fact]
        public async Task CategoryServiceGetter_WhenCategoryIdIsNegative_ShouldThrowArgumentOutOfRangeException()
        {
            //Arrange
            int Id = -15;
            Category category = null;
             
         
            //Act And Assert 
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async()=> await _categoryServiceGetter.GetCategoryByIdAsync(Id));
            _mockRepository.Verify(
        repo => repo.GetCategoryByIdAsync(Id),
        Times.Never
         );



        }

        #endregion
        #region GetAllCategoriesAsync

        [Fact]
        public async Task GetAllCategoriesAsync_ShouldReturnAllcategories()
        {
            //Arrange 
            IEnumerable<Category> categories = new List<Category>() 
            {
                new Category
                {
                    CategoryName = "test",
                    CategoryDescription = "test",
                    CategoryId = 1
                },
                new Category
                {
                    CategoryName = "test1",
                    CategoryDescription = "test1",
                    CategoryId = 2
                }
            
            };

            _mockRepository.Setup(temp => temp.GetAllCategoryAsync()).ReturnsAsync(categories);

            //Act
            var result = await _categoryServiceGetter.GetAllCategoriesAsync();

            //Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());

        }

        [Fact]
        public async Task GetAllCategoriesAsync_ShouldReturnEmptyList_WhenIsEmpty()
        {
            //Arrange 
            IEnumerable<Category> categories = new List<Category>();


            _mockRepository.Setup(temp => temp.GetAllCategoryAsync()).ReturnsAsync(categories);

            //Act
            var result = await _categoryServiceGetter.GetAllCategoriesAsync();

            //Assert
            Assert.Empty(result);
            Assert.NotNull(result);
        }
        #endregion
        #region CategoryServiceAdderAsync
        [Fact]
        public async Task CategoryServiceAdderAsync_WhenArgumentIsNull_ShouldThrowArgumentNullException() 
        {
            //Arrange
            AddCategoryDTO? addCategoryDTO = null;

            //Act And Arrange
            await Assert.ThrowsAsync<ArgumentNullException>(async()=>
            await _categoryServiceAdder.CategoryServiceAdderAsync(addCategoryDTO));
            
        }
        [Fact]
        public async Task CategoryServiceAdderAsync_ShouldAddArgument() 
        {
            //Arrange
            AddCategoryDTO addCategoryDTO = new AddCategoryDTO() 
            {
                CategoryDescription = "test description",
                CategoryName = "test"
            };
            Category category = new Category() 
            {
                CategoryId = 5 , 
                CategoryDescription = "test description",
                 CategoryName = "test"
            };
            _mockRepository.Setup(temp => temp.AddCategoryAsync(It.IsAny<Category>())).ReturnsAsync(true);

            //Act   
            var result = await _categoryServiceAdder.CategoryServiceAdderAsync(addCategoryDTO);

            //Assert 
             Assert.True(result);
          

        }
        #endregion
        #region DeleteCategoryAsync

        [Fact]
        public async Task DeleteCategoryAsync_WhenIdIsNegative_ShouldThrowArgumentOutOfRangeException() 
        {
            //Arrange
            int Id = -97;
            
            //Act And Assert
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>( async ()=> await _categoryServiceDeleter.DeleteCategoryAsync(Id));
        
        }

        [Fact]
        public async Task DeleteCategoryAsync_ShouldDeleteCategory() 
        {
            //Arrange 
            int id = 10; 
            _mockRepository.Setup(temp => temp.DeleteCategoryByIdAsync(id)).ReturnsAsync(true);

            //Act
            var result = await _categoryServiceDeleter.DeleteCategoryAsync(id);

            //Assert
            Assert.True(result);
           _mockRepository.Verify(temp => temp.DeleteCategoryByIdAsync(id), Times.Once());
        }

        [Fact]
        public async Task DeleteCategoryAsync_ShouldReturnFalse() 
        {
            //Arrange 
            int id = 10; 
            _mockRepository.Setup(temp => temp.DeleteCategoryByIdAsync(id)).ReturnsAsync(false);

            //Act
            var result = await _categoryServiceDeleter.DeleteCategoryAsync(id);

            //Assert
            Assert.False(result);
           _mockRepository.Verify(temp => temp.DeleteCategoryByIdAsync(id), Times.Once());
        }

        #endregion
        #region UpdateCategoryService
        [Fact]
        public async Task UpdateCategoryService_WhenIdIsNegative_ShouldThrowArgumentOutOfRangeException() 
        {
        
            //Arrange
            int id = -8;
            CategoryUpdateDTO categoryUpdateDTO = new CategoryUpdateDTO();
            //Act And Assert
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _categoryServiceUpdater.UpdateCategoryService(id, categoryUpdateDTO));
        }
        [Fact]
        public async Task UpdateCategoryService_WhenArgumentIsNull_ShouldBeFalse()
        {

            //Arrange
            int id = 8;
            CategoryUpdateDTO categoryUpdateDTO = null;
            //Act
            var result = await _categoryServiceUpdater.UpdateCategoryService(id, categoryUpdateDTO);
            //Assert
        }
        [Fact]
        public async Task UpdateCategoryService_WhenUpdates_ShouldReturnTrue()
        {
            // Arrange
            int id = 8;

            Category category = new Category()
            {
                CategoryDescription = "old description",
                CategoryName = "old name",
                CategoryId = id
            };

            CategoryUpdateDTO categoryUpdate = new CategoryUpdateDTO()
            {
                CategoryDescription = "test",
                CategoryName = "test"
            };

            _mockRepository
                .Setup(temp => temp.GetCategoryByIdAsync(id))
                .ReturnsAsync(category);

            _mockRepository
                .Setup(temp => temp.UpdateCategoryAsync(It.IsAny<Category>()))
                .ReturnsAsync(true);

            // Act
            var result = await _categoryServiceUpdater
                .UpdateCategoryService(id, categoryUpdate);

            // Assert
            Assert.True(result);

            Assert.Equal("test", category.CategoryName);
            Assert.Equal("test", category.CategoryDescription);

            _mockRepository.Verify(
                temp => temp.GetCategoryByIdAsync(id),
                Times.Once);

            _mockRepository.Verify(
                temp => temp.UpdateCategoryAsync(It.IsAny<Category>()),
                Times.Once);
        }
        #endregion

    }

}

 