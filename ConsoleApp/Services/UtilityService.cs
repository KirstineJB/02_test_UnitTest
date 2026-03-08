namespace ConsoleApp.Services;

public interface IUtilityService
{
    decimal CalculateDiscount(decimal orderAmount, bool isPremiumCustomer, DateTime orderDate);
}

public class UtilityService: IUtilityService
{
    public decimal CalculateDiscount(decimal orderAmount, bool isPremiumCustomer, DateTime orderDate)
    {
        if (orderAmount <= 0)
            throw new ArgumentException("Order amount must be positive");

        decimal discount = 0;

        if (isPremiumCustomer)
        {
            discount += 0.05m;
        }

        if (orderAmount > 1000)
        {
            discount += 0.03m;
        }

        if (orderDate.DayOfWeek == DayOfWeek.Saturday ||
            orderDate.DayOfWeek == DayOfWeek.Sunday)
        {
            discount += 0.02m;
        }

        if (discount > 0.10m)
        {
            discount = 0.10m;
        }

        return orderAmount * discount;
    }
}
