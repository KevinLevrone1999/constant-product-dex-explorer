using Xunit;
using ConstantProductDexExplorer.Services;
using ConstantProductDexExplorer.Models;

namespace ConstantProductDexExplorer.Tests.Services;

public class LiquidityPoolTests
{
    // TEST 1: Constructor Validation
    // Goal: Ensure the pool cannot be created with invalid (negative) reserves.
    [Fact]
    public void Constructor_WithNegativeReserves_ShouldThrowException()
    {
        // Arrange (Setup data)
        decimal invalidResA = -100m;
        decimal resB = 1000m;

        // Act & Assert (Action & Verification)
        // We expect an ArgumentException when passing negative values.
        Assert.Throws<ArgumentException>(() => new LiquidityPool(invalidResA, resB));
    }

    // TEST 2: Math Verification (Happy Path)
    // Goal: Check if the Swap formula calculates the output exactly as expected manually.
    [Fact]
    public void Swap_TokenAtoB_ShouldCalculateOutputCorrectly()
    {
        // Arrange
        // Pool: 100 A, 100 B. Fee: 0% (to simplify manual calculation).
        var pool = new LiquidityPool(100m, 100m, feePercentage: 0m); 
        decimal inputAmount = 10m;

        // Act
        // Formula: (x + dx) * (y - dy) = x * y
        // (100 + 10) * (100 - dy) = 100 * 100
        // 110 * (100 - dy) = 10000
        // 100 - dy = 90.9090...
        // dy = 9.0909...
        var result = pool.Swap(inputAmount, isTokenAtoB: true);

        // Assert
        Assert.Equal(inputAmount, result.AmountIn);
        Assert.Equal(9.0909m, result.AmountOut, 4); // Verify with 4 decimal precision
        Assert.Equal(110m, pool.ReserveTokenA); // Reserve A should increase by 10
    }

    // TEST 3: Slippage Logic
    // Goal: Ensure that large trades cause price impact (Slippage > 0).
    [Fact]
    public void Swap_LargeAmount_ShouldCauseHighSlippage()
    {
        // Arrange
        var pool = new LiquidityPool(10m, 1000m); // Small liquidity pool
        // Spot Price = 1000 / 10 = 100.
        
        // Act
        // Trying to swap 10 tokens (100% of current Reserve A size).
        var result = pool.Swap(10m, isTokenAtoB: true);

        // Assert
        // The effective price will be much worse than 100 due to scarcity.
        Assert.True(result.SlippagePercent > 0);
        Assert.True(result.EffectivePrice < result.SpotPrice);
    }

    // TEST 4: Input Validation
    // Goal: Ensure negative swap amounts are rejected.
    [Fact]
    public void Swap_NegativeInput_ShouldThrowException()
    {
        // Arrange
        var pool = new LiquidityPool(100m, 100m);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.Swap(-5m, true));
    }
    
    // TEST 5: Liquidity Limit
    // Goal: Ensure we cannot drain the pool entirely (mathematically or logically).
    [Fact]
    public void Swap_MassiveAmount_ShouldNotCrashButFollowFormula()
    {
        // Arrange
        var pool = new LiquidityPool(10m, 100m); // 100 B in reserve

        // Act
        // Attempt to swap a huge amount (1,000,000 A).
        // Formula limit: Output approaches 100 but never reaches it fully.
        var result = pool.Swap(1_000_000m, isTokenAtoB: true);

        // Assert
        // We should get ALMOST 100 B out, but strictly less than 100.
        Assert.True(result.AmountOut < 100m); 
        Assert.True(result.AmountOut > 99m); // It will be very close to 100
    }
}