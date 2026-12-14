namespace CheckoutControl.Core;

public class CheckoutService
{
    private readonly IDiscountService _discountService;

    public CheckoutService(IDiscountService discountService)
    {
        _discountService = discountService;
    }

    // Доставката е безплатна при сума ПОНЕ 100 евро.
    // В метода е оставена една умишлена логическа грешка.
    public bool IsFreeDelivery(decimal amount)
    {
        if (amount < 0m)
            throw new ArgumentOutOfRangeException();

        return amount >= 100m;
    }

    // При празен или само от интервали промокод няма отстъпка
    // и GetDiscount не трябва да се извиква.
    // За валиден промокод доставчикът връща фиксирана сума
    // на отстъпката (неотрицателна и не по-голяма от amount).
    public decimal CalculateFinalPrice(decimal amount, string? promoCode)
    {
        if (amount < 0m)
            throw new ArgumentOutOfRangeException();

        if (string.IsNullOrWhiteSpace(promoCode))
            return amount;

        decimal discount = _discountService.GetDiscount(promoCode);
        return amount - discount;
    }

  
}