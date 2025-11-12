using ProductApi.Application.Interfaces;
using ProducTApi.Presentation.Controllers;
using FakeItEasy;
using ProductApi.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using ProductApi.Application.DTOs;
using EcommerceSharedLibrary.Responses;

namespace UntitTest.ProductApi.Controlers
{
    public class ProductControllerTest
    {
        private readonly IProduct productInterface;
        private readonly ProductsController productsController;

        public ProductControllerTest()
        {
            // Set up dependincies
            productInterface = A.Fake<IProduct>();

            // Set up System Under Test = SUT
            productsController = new ProductsController(productInterface);
        }
        // Get all products
        [Fact]

        public async Task GetProduct_WhenProductExists_ReturnOkResponseWithProduct()
        {
            // arrange
            var products = new List<Product>()
            {
                new() { Id = 1, Name = "Product 1", Quantity = 10,Price = 100.70m },
                new() { Id = 2 ,Name = "Product 2", Quantity = 110 ,Price = 1004.70m }
            };

            // set up fake response for GetAllAsync method
            A.CallTo(() => productInterface.GetAllAsync()).Returns(products);

            // Act
            var result = await productsController.GetProducts();

            //Assert 
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);
            var returnedProducts = okResult.Value as IEnumerable<ProductDTO>;
            returnedProducts.Should().NotBeNull();
            returnedProducts.Should().HaveCount(2);
            returnedProducts!.First().Id.Should().Be(1);
            returnedProducts!.Last().Id.Should().Be(2);
        }

        [Fact]
        public async Task GetProduct_WhenProductExists_ReturnNotFoundResponse()
        {
            // Arrange
            var products = new List<Product>();

            // Set up fake response for GetAllAsync ()

            A.CallTo(()=> productInterface.GetAllAsync()).Returns(products);

            // Act
            var result = await productsController.GetProducts();

            // Assert 
            var notFoundResult = result.Result as NotFoundObjectResult;
            notFoundResult.Should().NotBeNull();
            notFoundResult!.StatusCode.Should().Be(StatusCodes.Status404NotFound);

            var message = notFoundResult.Value as string;
            message.Should().Be("No products detected in the database");
        }

        // Create Product

        [Fact]
        public async Task CreateProduct_whenModelStateIsInvalid_ReturnBadRequest()
        {
            // Arrange
            var productDTO = new ProductDTO(1, "Product 1", 34, 67.95m);
            productsController.ModelState.AddModelError("Name", "Required");

            //Act
            var result = await productsController.CreateProduct(productDTO);

            //Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        }

        [Fact]
        public async Task CreateProduct_WhenCreateIsSuccessfull_ReturnOkResponse()
        {
            // Arrange
            var productDTO = new ProductDTO(1, "Product 1", 34, 67.95m);
            var response = new Response(true, "Created");

            //Act
            A.CallTo(() => productInterface.CreateAsync(A<Product>.Ignored)).Returns(response);
            var result = await productsController.CreateProduct(productDTO);

            //Assert
            var okResult = result.Result as OkObjectResult;
            okResult!.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

            var responseResult = okResult.Value as Response;
            responseResult!.messege.Should().Be("Created");
            responseResult!.flag.Should().BeTrue();
        }

        [Fact]
        public async Task CreateProduct_WhenCreateIsFails_ReturnBadRequestResponse()
        {
            // Arrange
            var productDTO = new ProductDTO(1, "Product 1", 48, 67.95m);
            var response = new Response(false, "Failed");

            //Act
            A.CallTo(() => productInterface.CreateAsync(A<Product>.Ignored)).Returns(response);
            var result = await productsController.CreateProduct(productDTO);

            //Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult!.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);

            var responseResult = badRequestResult.Value as Response;
            responseResult.Should().NotBeNull();
            responseResult!.messege.Should().Be("Failed");
            responseResult!.flag.Should().BeFalse();
        }
        

        // Updated Product
        [Fact]
        public async Task UpdateProduct_WhenUpdateIsSuccessfull_ReturnOkResponse()
        {
            // Arrange
            var productDTO = new ProductDTO(1, "Product 1", 48, 92.95m);
            var response = new Response(true, "Updated");

            //Act
            A.CallTo(() => productInterface.CreateAsync(A<Product>.Ignored)).Returns(response);
            var result = await productsController.CreateProduct(productDTO);

            //Assert
            var okResult = result.Result as OkObjectResult;
            okResult!.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

            var responseResult = okResult.Value as Response;
            responseResult!.messege.Should().Be("Updated");
            responseResult!.flag.Should().BeTrue();

        }

        [Fact]
        public async Task UpdatProduct_WhenUpdateFails_ReturnBadRequestResponse()
        {
            // Arrange
            var productDTO = new ProductDTO(1, "Product 1", 50, 67.95m);
            var response = new Response(false, "Update Failed");
            A.CallTo(() => productInterface.UpdateAsync(A<Product>.Ignored)).Returns(response);

            //Act
            
            var result = await productsController.UpdateProduct(productDTO);

            //Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult!.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);

            var responseResult = badRequestResult.Value as Response;
            responseResult.Should().NotBeNull();
            responseResult!.messege.Should().Be("Update Failed");
            responseResult!.flag.Should().BeFalse();
        }

        //Delete Product
        [Fact]
        public async Task DeleteProduct_WhenDeleteIsSuccessfull_ReturnOkResponse()
        {
            // Arrange
            var productDTO = new ProductDTO(1, "Product 1", 48, 92.95m);
            var response = new Response(true, "Delete successfully");

            // Set up to get fake response from DeleteAsync()
            A.CallTo(() => productInterface.DeleteAsync(A<Product>.Ignored)).Returns(response);

            //Act

            var result = await productsController.DeleteProduct(productDTO);

            //Assert
            var okResult = result.Result as OkObjectResult;
            okResult!.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

            var responseResult = okResult.Value as Response;
            responseResult!.messege.Should().Be("Delete successfully");
            responseResult!.flag.Should().BeTrue();

        }

        [Fact]
        public async Task DeleteProduct_WhenDeleteFails_ReturnBadRequestResponse()
        {
            // Arrange
            var productDTO = new ProductDTO(1, "Product 1", 48, 67.95m);
            var response = new Response(false, "Delete Failed");

            // Set up to get fake response from DeleteAsync()
            A.CallTo(() => productInterface.DeleteAsync(A<Product>.Ignored)).Returns(response);

            //Act
            var result = await productsController.DeleteProduct(productDTO);

            //Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult!.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);

            var responseResult = badRequestResult.Value as Response;
            responseResult.Should().NotBeNull();
            responseResult!.messege.Should().Be("Delete Failed");
            responseResult!.flag.Should().BeFalse();
        }
    }
}

