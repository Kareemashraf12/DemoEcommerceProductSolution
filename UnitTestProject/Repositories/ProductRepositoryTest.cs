using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ProductApi.Domain.Entities;
using ProductApi.Infrastructure.Data;
using ProductApi.Infrastructure.Repositories;
using System.Linq.Expressions;
namespace UntitTest.ProductApi.Repositories
{
    public class ProductRepositoryTest
    {
        private readonly ProductDbContext productDbContext;
        private readonly ProductRepository productRepository;

        public ProductRepositoryTest()
        {
            var options = new DbContextOptionsBuilder<ProductDbContext>().UseInMemoryDatabase(databaseName: "ProductDb").Options;

            productDbContext = new ProductDbContext(options);
            productRepository = new ProductRepository(productDbContext);
        }

        // Create Product 
        [Fact]
        public async Task CreateAsync_WhenProductAlreadyExist_ReturnErorrResponse()
        {
            //Arrange
            var existingProduct = new Product { Name = "ExistingProduct" };
            productDbContext.products.Add(existingProduct);
            await productDbContext.SaveChangesAsync();

            // Act
            var result = await productRepository.CreateAsync(existingProduct);

            // Assert
            result.Should().NotBeNull();
            result.flag.Should().BeFalse();
            result.messege.Should().Be("ExistingProduct already added");
        }


        [Fact]
        public async Task CreateProduct_WhenProductDoesNotExist_AddProductAndReturnSuccessResponse()
        {
            // Arrange 
            var product = new Product { Name = "New Product" };

            // Act
            var result = await productRepository.CreateAsync(product);

            // Assert
            result.Should().NotBeNull();
            result.flag.Should().BeTrue();
            result.messege.Should().Be("New Product added to database successfully");
        }

        // Delete Product
        [Fact]
        public async Task DeleteAsync_WhenProductIsFound_ReturnsSuccessResponse()
        {
            // Arrange 
            var product = new Product { Id = 1, Name = "Existing Product", Price = 78.52m, Quantity = 5 };

            // Act
            var result = await productRepository.DeleteAsync(product);

            // Assert
            result.Should().NotBeNull();
            result.flag.Should().BeTrue();
            result.messege.Should().Be("Existing Product deleted successfully");
        }

        // Delete Product
        [Fact]
        public async Task DeleteAsync_WhenProductIsNotFound_ReturnNotFoundResponse()
        {
            // Arrange 
            var product = new Product { Id = 1, Name = "NonExisting Product", Price = 78.52m, Quantity = 5 };

            // Act
            var result = await productRepository.DeleteAsync(product);

            // Assert
            result.Should().NotBeNull();
            result.flag.Should().BeFalse();
            result.messege.Should().Be("NonExisting Product not found");
        }

        // Get Product By ID
        [Fact]
        public async Task FindByIdAsync_WhenProductIsFound_ReturnsProduct()
        {
            // Arrange
            var product = new Product() { Id = 1, Name = "ExistingProduct", Price = 78.52m, Quantity = 5 };
            productDbContext.products.Add(product);
            await productDbContext.SaveChangesAsync();

            // Act
            var result = await productRepository.FindByIdAsync(product.Id);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(2);
            result.Name.Should().Be("ExistingProduct");

        }

        [Fact]
        public async Task FindByIdAsync_WhenProductIsNotFound_ReturnNull()
        {
            // Arrange
          

            // Act
            var result = await productRepository.FindByIdAsync(99);

            // Assert
            result.Should().BeNull();
            

        }

        // Get All Product
        [Fact]
        public async Task GetAllAsync_WhenProductsAreFound_ReturnProducts()
        {
            // Arrange 
            var products = new List<Product>()
            {
                new() { Id = 1, Name = "Product 1" },
                new() { Id = 2, Name = "Product 2" }
            };
            productDbContext.products.AddRange(products);
            await productDbContext.SaveChangesAsync();

            // Act 
            var result = await productRepository.GetAllAsync();

            // Assert 
            result.Should().NotBeNull();
            result.Count().Should().Be(2);
            result.Should().Contain(p => p.Name == "Product 1");
            result.Should().Contain(p => p.Name == "Product 2");
        }

        [Fact]
        public async Task GetAllAsync_WhenProductsAreNotFound_ReturnNull()
        {
            // Arrange 
            
            // Act 
            var result = await productRepository.GetAllAsync();

            // Assert 
            result.Should().BeNull();

        }


        // Get By Any Type (INT , STRING ,DOUBLE , BOOL)
        [Fact]
        public async Task GetByAsync_WhenProductIsFound_ReturnProduct()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Product 1" };
            productDbContext.products.Add(product);
            await productDbContext.SaveChangesAsync();
            Expression<Func<Product, bool>> predicate = p => p.Name == "Produt 1";

            // Act 
            var result = await productRepository.getByAsync(predicate);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be("Product 1");
        }

        [Fact]
        public async Task GetByAsync_WhenProductIsNotFound_ReturnNull()
        {
            // Arrange
     
            Expression<Func<Product, bool>> predicate = p => p.Name == "Produt 2";

            // Act 
            var result = await productRepository.getByAsync(predicate);

            // Assert
            result.Should().BeNull();
            
        }

        // Update Product
        [Fact]
        public async Task UpdateProduct_WhenProductIsUpdatedSuccessfully_ReturnSuccessResponse()
        {

            //Arrange
            var product = new Product {Id= 1 , Name = "Product 1" };
            productDbContext.products.Add(product);
            await productDbContext.SaveChangesAsync();

            // Act 
            var result = await productRepository.UpdateAsync(product);

            // Assert 
            result.Should().NotBeNull();
            result.flag.Should().BeTrue();
            result.messege.Should().Be("Product 1 is updated successfully");
        }

        [Fact]
        public async Task UpdateProduct_WhenProductIsNotFound_ReturnErorrResponse()
        {
            // Arrange
            var updateProduct = new Product() { Id = 1, Name = "Product 22" };

            // Act 
            var result = await productRepository.UpdateAsync(updateProduct);

            // Assert 
            result.Should().NotBeNull();
            result.flag.Should().BeFalse();
            result.messege.Should().Be("Product 22 not found");
        }
    }
}

