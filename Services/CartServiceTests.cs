using Xunit;
using SmartCart.Api.Services;
using SmartCart.Api.Repositories;
using SmartCart.Api.Models;
using System;

namespace SmartCart.Api.Tests.Services
{
    public class CartServiceTests
    {
        private readonly CartService _cartService;
        private readonly CartRepository _cartRepo;
        private readonly ProductRepository _productRepo;

        public CartServiceTests()
        {
            _cartRepo = new CartRepository();
            _productRepo = new ProductRepository();

            // Create a cart for testing
            var cart = _cartRepo.Create();

            _cartService = new CartService(_cartRepo, _productRepo);
        }

        // ✅ Test 1: Coupon Validation
        [Fact]
        public void ApplyCoupon_FLAT50_ShouldApplyDiscount_WhenSubtotalAbove500()
        {
            // Arrange
            var cart = _cartRepo.Create();
            _cartService.AddOrUpdateItem(cart.Id, 1, 1); // Laptop = 800

            // Act
            var discount = _cartService.ApplyCoupon(cart.Id, "FLAT50");

            // Assert
            Assert.Equal(50, discount);
        }

        // ✅ Test 2: Checkout Pricing
        [Fact]
        public void Checkout_ShouldCalculateCorrectTotal_WithSAVE10()
        {
            // Arrange
            var cart = _cartRepo.Create();
            _cartService.AddOrUpdateItem(cart.Id, 1, 2); // 800 * 2 = 1600

            _cartService.ApplyCoupon(cart.Id, "SAVE10");

            // Act
            var result = _cartService.Checkout(cart.Id);

            // Assert
            Assert.Equal(1600, result.Subtotal);
            Assert.Equal(160, result.Discount); // 10%
            Assert.Equal(1440, result.Total);
        }

        // ✅ Test 3: Stock Error Scenario
        [Fact]
        public void AddItem_ShouldThrowException_WhenQuantityExceedsStock()
        {
            // Arrange
            var cart = _cartRepo.Create();

            // Act & Assert
            var exception = Assert.Throws<Exception>(() =>
                _cartService.AddOrUpdateItem(cart.Id, 1, 1000) // stock is less
            );

            Assert.Equal("Requested quantity exceeds stock.", exception.Message);
        }
        [Fact]
public void ApplyCoupon_ShouldFail_ForInvalidCoupon()
{
    var cart = _cartRepo.Create();

    var ex = Assert.Throws<Exception>(() =>
        _cartService.ApplyCoupon(cart.Id, "INVALID")
    );

    Assert.Equal("Invalid coupon code.", ex.Message);
}
    }
}