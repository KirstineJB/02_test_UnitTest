using ConsoleApp.Services;

namespace ConsoleApp.Tests.Services;

// Fixed dates used across all tests.
// Monday 2026-03-09 is a weekday  → Node C (Saturday||Sunday) is false
// Saturday 2026-03-07             → Node C is true  (Sat=true,  Sun=false) — MCDC case 1
// Sunday   2026-03-08             → Node C is true  (Sat=false, Sun=true)  — MCDC case 2
public class UtilityServiceTests
{
    private static readonly DateTime Weekday  = new(2026, 3, 9);   // Monday
    private static readonly DateTime Saturday = new(2026, 3, 7);
    private static readonly DateTime Sunday   = new(2026, 3, 8);

    private readonly UtilityService _sut = new();

    // -----------------------------------------------------------------------
    // Guard clause: orderAmount <= 0
    // -----------------------------------------------------------------------

    [Fact]
    public void ThrowsArgumentException_WhenOrderAmountIsZero()
    {
        // Boundary value: 0 is exactly the condition boundary (amount <= 0 → true)
        Assert.Throws<ArgumentException>(() =>
            _sut.CalculateDiscount(0m, false, Weekday));
    }

    [Fact]
    public void ThrowsArgumentException_WhenOrderAmountIsNegative()
    {
        Assert.Throws<ArgumentException>(() =>
            _sut.CalculateDiscount(-1m, false, Weekday));
    }

    // -----------------------------------------------------------------------
    // Base case: no discount conditions met
    // -----------------------------------------------------------------------

    [Fact]
    public void ReturnsZeroDiscount_WhenNonPremium_Weekday_AmountAtOrBelow1000()
    {
        // Node A=false, Node B=false, Node C=false → discount=0
        decimal result = _sut.CalculateDiscount(500m, false, Weekday);

        Assert.Equal(0m, result);
    }

    // -----------------------------------------------------------------------
    // Single condition true — node isolation
    // -----------------------------------------------------------------------

    [Fact]
    public void Returns5PctDiscount_WhenPremiumCustomer_Weekday_AmountUnder1000()
    {
        // Node A=true, B=false, C=false → discount=0.05 → 500 * 0.05 = 25
        decimal result = _sut.CalculateDiscount(500m, true, Weekday);

        Assert.Equal(25m, result);
    }

    [Fact]
    public void Returns3PctDiscount_WhenNonPremium_Weekday_AmountOver1000()
    {
        // Node A=false, B=true, C=false → discount=0.03 → 2000 * 0.03 = 60
        decimal result = _sut.CalculateDiscount(2000m, false, Weekday);

        Assert.Equal(60m, result);
    }

    [Fact]
    public void Returns2PctDiscount_WhenNonPremium_SaturdayOrder_AmountUnder1000()
    {
        // MCDC Node C: Saturday=true, Sunday=false → condition true
        // Node A=false, B=false, C=true → discount=0.02 → 500 * 0.02 = 10
        decimal result = _sut.CalculateDiscount(500m, false, Saturday);

        Assert.Equal(10m, result);
    }

    [Fact]
    public void Returns2PctDiscount_WhenNonPremium_SundayOrder_AmountUnder1000()
    {
        // MCDC Node C: Saturday=false, Sunday=true → condition true (independent of Saturday)
        // Node A=false, B=false, C=true → discount=0.02 → 500 * 0.02 = 10
        decimal result = _sut.CalculateDiscount(500m, false, Sunday);

        Assert.Equal(10m, result);
    }

    // -----------------------------------------------------------------------
    // Combined discounts (two conditions true)
    // -----------------------------------------------------------------------

    [Fact]
    public void Returns8PctDiscount_WhenPremiumCustomer_Weekday_AmountOver1000()
    {
        // Node A=true (+0.05), B=true (+0.03), C=false → discount=0.08 → 2000 * 0.08 = 160
        decimal result = _sut.CalculateDiscount(2000m, true, Weekday);

        Assert.Equal(160m, result);
    }

    [Fact]
    public void Returns7PctDiscount_WhenPremiumCustomer_SaturdayOrder_AmountUnder1000()
    {
        // Node A=true (+0.05), B=false, C=true (+0.02) → discount=0.07 → 500 * 0.07 = 35
        decimal result = _sut.CalculateDiscount(500m, true, Saturday);

        Assert.Equal(35m, result);
    }

    [Fact]
    public void Returns5PctDiscount_WhenNonPremium_SundayOrder_AmountOver1000()
    {
        // Node A=false, B=true (+0.03), C=true (+0.02) → discount=0.05 → 2000 * 0.05 = 100
        decimal result = _sut.CalculateDiscount(2000m, false, Sunday);

        Assert.Equal(100m, result);
    }

    // -----------------------------------------------------------------------
    // All conditions true — cap boundary
    // -----------------------------------------------------------------------

    [Fact]
    public void Returns10PctDiscount_WhenAllDiscountsApply_CapNotExceeded()
    {
        // Node A=true (+0.05), B=true (+0.03), C=true (+0.02) → discount=0.10 exactly
        // Node D: 0.10 > 0.10 is FALSE → cap branch is not entered (dead code with current rules)
        // 2000 * 0.10 = 200
        decimal result = _sut.CalculateDiscount(2000m, true, Saturday);

        Assert.Equal(200m, result);
    }

    // -----------------------------------------------------------------------
    // Boundary values for orderAmount > 1000 (Node B)
    // -----------------------------------------------------------------------

    [Fact]
    public void ReturnsZeroDiscount_WhenAmountIsExactly1000()
    {
        // Boundary: 1000 is NOT > 1000, so Node B stays false
        // Node A=false, B=false, C=false → discount=0
        decimal result = _sut.CalculateDiscount(1000m, false, Weekday);

        Assert.Equal(0m, result);
    }

    [Fact]
    public void Returns3PctDiscount_WhenAmountIsJustAbove1000()
    {
        // Boundary: 1000.01 > 1000 is true → Node B fires
        // Node A=false, B=true (+0.03), C=false → 1000.01 * 0.03 = 30.0003
        decimal result = _sut.CalculateDiscount(1000.01m, false, Weekday);

        Assert.Equal(1000.01m * 0.03m, result);
    }
}
