namespace CheckoutControl.Core;

// Зависимостта, която учениците трябва да заместят чрез Moq.
public interface IDiscountService
{
    decimal GetDiscount(string promoCode, decimal v);
}
