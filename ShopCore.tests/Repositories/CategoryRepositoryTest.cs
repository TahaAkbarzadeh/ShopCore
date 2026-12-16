using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ShopCore.Core.Entities;
using ShopCore.Core.RepositoryContracts;
using ShopCore.Infrastucture.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.tests.Repositories
{
    public class CategoryRepositoryTest
    {
        #region GetAllCategoryAsync
        [Fact]
        //This Test is About Being Sure GetAllCategoryRetrunws All data or not

        public async Task GetAllCategoryAsync_ShouldReturnAllCategories()
        {
            // Arrange
            using var factory = new TestDbContextFactory();
            await using var context = factory.CreateContext();

            var countBefore = context.Categories.Count();   // تعداد Seed

            context.Categories.AddRange(
                new Category { CategoryName = "Tablet", CategoryDescription = "Tablet Products" },
                new Category { CategoryName = "Camera", CategoryDescription = "Camera Products" });
            await context.SaveChangesAsync();

            var repository = new CategoryRepositiry(context);

            // Act
            var result = await repository.GetAllCategoryAsync();

            // Assert
            Assert.Equal(countBefore + 2, result.Count());
            Assert.Contains(result, c => c.CategoryName == "Tablet");
            Assert.Contains(result, c => c.CategoryName == "Camera");
        }
        #endregion
        #region AddCategoryAsync
        [Fact]
        public async Task AddCategoryAsync_ShouldThrowException_WhenCategoryIsAdded()
        {
            //Arrange
            using var factory = new TestDbContextFactory();
            await using var Context = factory.CreateContext();
            var repository = new CategoryRepositiry(Context);
            Category category = null!;

            //Act And Assert
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await repository.AddCategoryAsync(category));

        }
        #endregion
        #region DeleteCategoryByIdAsync
        [Fact]
        public async Task DeleteCategoryByIdAsync_ShouldReturnTrue_IfDeletingIsSuccessful()
        {
            //Arrange
            using var factory = new TestDbContextFactory();
            await using var context = factory.CreateContext();
            CategoryRepositiry repositiry = new CategoryRepositiry(context);
            context.Categories.AddRange(
                new Category { CategoryName = "Tablet", CategoryDescription = "Tablet Products", CategoryId = 55 },
                new Category { CategoryName = "Camera", CategoryDescription = "Camera Products" });
            await context.SaveChangesAsync();
            var countBefore = context.Categories.Count();

            //Act
            bool result = await repositiry.DeleteCategoryByIdAsync(55);

            //Assert
            Assert.True(result);
            Assert.Equal(countBefore - 1, await context.Categories.CountAsync());
        }
        public async Task DeleteCategoryByIdAsync_ShouldThrowArgumentOutOfRangeException_WhenIdIsNegative()
        {
            //Arrange
            using var factory = new TestDbContextFactory();
            await using var context = factory.CreateContext();
            CategoryRepositiry repositiry = new CategoryRepositiry(context);

            //Act And Assert
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () => await repositiry.DeleteCategoryByIdAsync(-5));

        }
        public async Task DeleteCategoryByIdAsync_ShouldReturnFalse_WhenCategoryDoesNotExist()
        {
            //Arrange
            using var factory = new TestDbContextFactory();
            await using var context = factory.CreateContext();
            CategoryRepositiry repositiry = new CategoryRepositiry(context);

            //Act
            var result = await repositiry.DeleteCategoryByIdAsync(1000);
            //Assert
            Assert.False(result);
        }

        #endregion
        #region GetCategoryByIdAsync
        [Fact]
        public async Task GetCategoryByIdAsync_ShouldReturnCategory_WhenIdIsInRange()
        {
            //Arrange
            var factpry = new TestDbContextFactory();
            await using var Context = factpry.CreateContext();
            CategoryRepositiry repositiry = new CategoryRepositiry(Context);
            Category? category = new Category() { CategoryId = 111, CategoryDescription = "Book", CategoryName = "Books" };
            await Context.Categories.AddAsync(category);
            await Context.SaveChangesAsync();

            //Act
             Category? category1  = await repositiry.GetCategoryByIdAsync(111);

            //Assert
            Assert.Equal(category.CategoryId , category1.CategoryId );
            Assert.Equal(category.CategoryName , category1.CategoryName);
            Assert.NotNull(category1);

        }
        [Fact]
        public async Task GetCategoryByIdAsync_ShouldThrowArgumentOutOfRangeException_WhenIdIsNegative()
        {
            //Arrange
            var factpry = new TestDbContextFactory();
            await using var Context = factpry.CreateContext();
            CategoryRepositiry repositiry = new CategoryRepositiry(Context);


            //Act And Arrange
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () =>
            await repositiry.GetCategoryByIdAsync(-5)
            );
 
        }
        [Fact]
        public async Task GetCategoryByIdAsync_ShouldReturnNull_WhenCategoryDoesNotExist()
        {
            // Arrange
            using var factory = new TestDbContextFactory();
            await using var context = factory.CreateContext();

            var repository = new CategoryRepositiry(context);

            // Act
            var result = await repository.GetCategoryByIdAsync(1000);

            // Assert
            Assert.Null(result);
        }
        #endregion
        #region UpdateCategoryAsync
        [Fact]
        public async Task UpdateCategoryAsync_ShouldThrowArgumentNullException_WhenParameterIsNull() 
        {
            //Arrange
            var Factory = new TestDbContextFactory();
            await using var context = Factory.CreateContext();
            CategoryRepositiry repositiry = new CategoryRepositiry(context);

            //Act And Arrange
            await Assert.ThrowsAsync<ArgumentNullException>(async () =>
                await repositiry.UpdateCategoryAsync(null!)
            );

            
        }
        [Fact]
        public async Task UpdateCategoryAsync_ShouldThrowArgumentOutOfRangeException_WhenCategoryIdIsNegative() 
        {
            //Arrange
            var Factory = new TestDbContextFactory();
            await using var context = Factory.CreateContext();
            CategoryRepositiry repositiry = new CategoryRepositiry(context);
            Category category = new Category() { CategoryId = -8, CategoryDescription = "book", CategoryName = "book" };

            //Act And Arrange
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () =>
                await repositiry.UpdateCategoryAsync(category)
            );
        }
        [Fact]
        public async Task UpdateCategoryAsync_ShouldReturnFalse_WhenCategoryIsNotInDataBase() 
        {
            //Arrange
            var Factory = new TestDbContextFactory();
            await using var context = Factory.CreateContext();
            CategoryRepositiry repositiry = new CategoryRepositiry(context);
            Category category = new Category() { CategoryId = 654, CategoryDescription = "book", CategoryName = "book" };

            //Act 
            bool result = await repositiry.UpdateCategoryAsync(category);

            //Assert
            Assert.False(result);
        }
        [Fact]
        public async Task UpdateCategoryAsync_ShouldReturnTrue_WhenCategoryIsInDataBase() 
        {
            //Arrange
            var Factory = new TestDbContextFactory();
            await using var context = Factory.CreateContext();
            CategoryRepositiry repositiry = new CategoryRepositiry(context);
            Category category = new Category() { CategoryId = 654, CategoryDescription = "book", CategoryName = "book" };
            Category category1 = new Category() { CategoryId = 654, CategoryDescription = "Electric", CategoryName = "Electric" };
            await repositiry.AddCategoryAsync(category);

            //Act 
            bool result = await repositiry.UpdateCategoryAsync(category1);
            Category? categoryUpdated = await repositiry.GetCategoryByIdAsync(654);
            //Assert
            Assert.True(result);
            Assert.NotNull(categoryUpdated);
            Assert.Equal("Electric", categoryUpdated.CategoryName);
            Assert.Equal("Electric", categoryUpdated.CategoryDescription);
        }



        #endregion
    }
}