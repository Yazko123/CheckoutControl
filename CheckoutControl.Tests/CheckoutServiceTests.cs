using CheckoutControl.Core;
using Moq;
using NUnit.Framework;

namespace CheckoutControl.Tests;

[TestFixture]
public class CheckoutServiceTests
{
    [Test]
    public void IsFreeDelivery_Amount150_ReturnsTrue()
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        bool actual = checkout.IsFreeDelivery(150m);

        Assert.That(actual, Is.True);
    }

    [TestCase(99, false)]
    [TestCase(100, true)]
    [TestCase(101, true)]
    public void IsFreeDelivery_Amounts_ReturnsExpectedResult(
        decimal amount, bool expected)
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        bool actual = checkout.IsFreeDelivery(amount);

        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void IsFreeDelivery_NegativeAmount_ThrowsArgumentOutOfRangeException()
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => checkout.IsFreeDelivery(-1m));
    }

    [Test]
    public void ApplyPromoCode_SAVE10_ReturnsDiscount()
    {
        var discountMock = new Mock<IDiscountService>();

        discountMock.Setup(x => x.GetDiscount("SAVE10", 100m))
                    .Returns(10m);

        var checkout = new CheckoutService(discountMock.Object);

        var actual = checkout.GetDiscount("SAVE10", 100m);

        Assert.That(actual, Is.EqualTo(90m));
    }

    [Test]
    public void ApplyPromoCode_SAVE10_CallsServiceOnce()
    {
        var discountMock = new Mock<IDiscountService>();

        discountMock.Setup(x => x.GetDiscount("SAVE10", 100m))
                    .Returns(10m);

        var checkout = new CheckoutService(discountMock.Object);

        checkout.GetDiscount("SAVE10", 100m);

        discountMock.Verify(
            x => x.GetDiscount("SAVE10", 100m),
            Times.Once);
    }

    [Test]
    public void ApplyPromoCode_EmptyCode_DoesNotCallService()
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        checkout.GetDiscount("", 100m);

        discountMock.Verify(
            x => x.GetDiscount(It.IsAny<string>(), It.IsAny<decimal>()),
            Times.Never);
    }

    [Test]
    public void ApplyPromoCode_WhitespaceCode_DoesNotCallService()
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        checkout.GetDiscount("   ", 100m);

        discountMock.Verify(
            x => x.GetDiscount(It.IsAny<string>(), It.IsAny<decimal>()),
            Times.Never);
    }

    [Test]
    public void ApplyPromoCode_NegativeAmount_ThrowsException()
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => checkout.GetDiscount("SAVE10", -1m));
    }

    [Test]
    public void ApplyPromoCode_DiscountGreaterThanAmount_ThrowsException()
    {
        var discountMock = new Mock<IDiscountService>();

        discountMock.Setup(x => x.GetDiscount("SAVE10", 100m))
                    .Returns(150m);

        var checkout = new CheckoutService(discountMock.Object);

        Assert.Throws<InvalidOperationException>(
            () => checkout.GetDiscount("SAVE10", 100m));
    }

    [Test]
    public void ApplyPromoCode_NegativeDiscount_ThrowsException()
    {
        var discountMock = new Mock<IDiscountService>();

        discountMock.Setup(x => x.GetDiscount("SAVE10", 100m))
                    .Returns(-10m);

        var checkout = new CheckoutService(discountMock.Object);

        Assert.Throws<InvalidOperationException>(
            () => checkout.GetDiscount("SAVE10", 100m));
    }
}