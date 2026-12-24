using DataEntities;

 namespace TinyShop.Tests;

 public class ProductTests
 {
     [Fact]
     public void Product_NewInstance_HasDefaultValues()
     {
         // Arrange & Act
         var product = new Product();

         // Assert
         Assert.Equal(0, product.Id);
         Assert.Null(product.Name);
         Assert.Null(product.Description);
         Assert.Equal(0m, product.Price);
         Assert.Null(product.ImageUrl);
     }

     [Theory]
     [InlineData(1)]
     [InlineData(42)]
     [InlineData(0)]
     public void Id_SetValue_ReturnsExpectedValue(int expectedId)
     {
         var product = new Product();

         product.Id = expectedId;

         Assert.Equal(expectedId, product.Id);
     }

     [Theory]
     [InlineData("Test Product")]
     [InlineData("")]
     [InlineData(null)]
     public void Name_SetValue_ReturnsExpectedValue(string? expectedName)
     {
         var product = new Product();

         product.Name = expectedName;

         Assert.Equal(expectedName, product.Name);
     }

     [Theory]
     [InlineData("A product description")]
     [InlineData("")]
     [InlineData(null)]
     public void Description_SetValue_ReturnsExpectedValue(string? expectedDescription)
     {
         var product = new Product();

         product.Description = expectedDescription;

         Assert.Equal(expectedDescription, product.Description);
     }

     [Theory]
     [InlineData(0)]
     [InlineData(19.99)]
     [InlineData(999.99)]
     public void Price_SetValue_ReturnsExpectedValue(double price)
     {
         var product = new Product();
         var expectedPrice = (decimal)price;

         product.Price = expectedPrice;

         Assert.Equal(expectedPrice, product.Price);
     }

     [Theory]
     [InlineData("product.png")]
     [InlineData("")]
     [InlineData(null)]
     public void ImageUrl_SetValue_ReturnsExpectedValue(string? expectedImageUrl)
     {
         var product = new Product();

         product.ImageUrl = expectedImageUrl;

         Assert.Equal(expectedImageUrl, product.ImageUrl);
     }
 }
