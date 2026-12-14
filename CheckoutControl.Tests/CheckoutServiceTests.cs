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

    // ТУК ДОБАВЕТЕ СВОИТЕ ТЕСТОВЕ.
    // 1) [TestCase] за 99, 100 и 101
    // 2) Assert.Throws при отрицателна сума
    // 3) Setup / Returns + Assert.That за промокод SAVE10
    // 4) Verify / Times.Once за SAVE10
    // 5) Verify / Times.Never за празен промокод

    //01
    [TestCase(99, false)]
    [TestCase(100, true)]
    [TestCase(101, true)]
    public void IsFreeDelivery_BoundaryValues_ReturnsExpectedResult(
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


    //03
    [Test]
    public void IsFreeDelivery_NegativeAmount_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => checkout.IsFreeDelivery(-1m)
        );
    }


    //04
    [Test]
    public void CalculateFinalPrice_Save10_Returns70()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();

        discountMock
            .Setup(x => x.GetDiscount("SAVE10"))
            .Returns(10m);

        var checkout = new CheckoutService(discountMock.Object);

        // Act
        decimal actual = checkout.CalculateFinalPrice(80m, "SAVE10");

        // Assert
        Assert.That(actual, Is.EqualTo(70m));

        //05
        //Verify
        discountMock.Verify(
        x => x.GetDiscount("SAVE10"),
        Times.Once()
        );
    }


    //06
    [Test]
    public void CalculateFinalPrice_EmptyPromoCode_ReturnsOriginalPrice()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        // Act
        decimal actual = checkout.CalculateFinalPrice(80m, "");

        // Assert
        Assert.That(actual, Is.EqualTo(80m));

        // Verify
        discountMock.Verify(
            x => x.GetDiscount(It.IsAny<string>()),
            Times.Never()
        );
    }
}
