
using CheckoutControl.Core;
using Moq;
using NUnit.Framework;

namespace CheckoutControl.Tests;

[TestFixture]
public class CheckoutServiceTests
{
    // Един примерен тест. НЕ го изтривайте.
    [Test]
    public void IsFreeDelivery_Amount150_ReturnsTrue()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        // Act
        bool actual = checkout.IsFreeDelivery(150m);

        // Assert
        Assert.That(actual, Is.True);
    }

    [TestCase(99, false)]
    [TestCase(100, false)]
    [TestCase(101, false)]
    public void IsFreeDelivery_Amounts_ReturnsExpectedResult(
        decimal amount, bool expected)
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        // Act
        bool actual = checkout.IsFreeDelivery(amount);

        // Assert
        Assert.That(actual, Is.EqualTo(expected));
    }

    // 2) Assert.Throws при отрицателна сума
    [Test]
    public void IsFreeDelivery_NegativeAmount_ThrowsArgumentException()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => checkout.IsFreeDelivery(-1m));
    }

    // 3) Setup / Returns + Assert.That за промокод SAVE10
    [Test]
    public void ApplyPromoCode_SAVE10_ReturnsDiscount()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();

        discountMock.Setup(x => x.ApplyDiscount("SAVE10", 100m))
                    .Returns(10m);

        var checkout = new CheckoutService(discountMock.Object);

        // Act
        var actual = checkout.ApplyPromoCode("SAVE10", 100m);

        // Assert
        Assert.That(actual, Is.EqualTo(10m));
    }


}