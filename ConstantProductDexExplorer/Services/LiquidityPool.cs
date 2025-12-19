using ConstantProductDexExplorer.Models;

namespace ConstantProductDexExplorer.Services;

/// <summary>
/// Represents a Liquidity Pool based on the Constant-Product AMM model (Uniswap V2).
/// Core concept: The pool holds two reserves (Token A and Token B). 
/// The product of these reserves (k) must remain constant after every trade (ignoring fees).
/// Formula: x * y = k
/// </summary>
public class LiquidityPool
{
    // 'x' in the formula: Reserve of the first token
    public decimal ReserveTokenA { get; private set; } 
    
    // 'y' in the formula: Reserve of the second token
    public decimal ReserveTokenB { get; private set; }
    
    // The trading fee (e.g., 0.003 for 0.3%). This fee is added to the reserves, increasing 'k' slightly over time.
    public decimal FeePercentage { get; }

    public LiquidityPool(decimal initialReserveA, decimal initialReserveB, decimal feePercentage = 0.003m)
    {
        // Validation: We cannot have a pool with negative or zero money.
        if (initialReserveA <= 0 || initialReserveB <= 0)
            throw new ArgumentException("Reserves must be positive values.");

        // Validation: Fee cannot be negative or more than 100%.
        if (feePercentage < 0 || feePercentage >= 1)
            throw new ArgumentException("Fee must be between 0 and 1.");
            
        ReserveTokenA = initialReserveA;
        ReserveTokenB = initialReserveB;
        FeePercentage = feePercentage;
    }

    /// <summary>
    /// Calculates the current market price based purely on the ratio of reserves.
    /// This is the "Spot Price" — the price for an infinitely small trade.
    /// </summary>
    public decimal GetSpotPrice(bool isTokenAtoB)
    {
        // If buying B with A, Price = Reserve B / Reserve A
        return isTokenAtoB 
            ? ReserveTokenB / ReserveTokenA 
            : ReserveTokenA / ReserveTokenB;
    }

    /// <summary>
    /// Executes a token swap using the Constant Product formula.
    /// </summary>
    /// <param name="amountIn">How much the user wants to sell.</param>
    /// <param name="isTokenAtoB">Direction: True if selling A for B, False if selling B for A.</param>
    public SwapResult Swap(decimal amountIn, bool isTokenAtoB)
    {
        if (amountIn <= 0)
            throw new ArgumentOutOfRangeException(nameof(amountIn), "Amount must be greater than zero.");
            
        // Map class fields to generic "In" (x) and "Out" (y) variables for the formula.
        // If direction is A -> B: ReserveIn = A, ReserveOut = B
        decimal reserveIn = isTokenAtoB ? ReserveTokenA : ReserveTokenB;
        decimal reserveOut = isTokenAtoB ? ReserveTokenB : ReserveTokenA;

        // --- STEP 1: Fee Calculation ---
        // In Uniswap V2, the fee is deducted from the input amount BEFORE the swap calculation.
        // Effective Input = AmountIn * (1 - 0.003)
        decimal amountInWithFee = amountIn * (1 - FeePercentage);

        // --- STEP 2: Calculate Output (dy) using x * y = k ---
        // Formula derivation:
        // (ReserveIn + AmountInWithFee) * (ReserveOut - AmountOut) = ReserveIn * ReserveOut
        // Let: x = ReserveIn, y = ReserveOut, dx = AmountInWithFee, dy = AmountOut
        // (x + dx) * (y - dy) = x * y
        // y - dy = (x * y) / (x + dx)
        // dy = y - [(x * y) / (x + dx)]
        // dy = (y * dx) / (x + dx)
        
        decimal numerator = amountInWithFee * reserveOut;      // y * dx
        decimal denominator = reserveIn + amountInWithFee;     // x + dx
        decimal amountOut = numerator / denominator;
            
        // Safety check: Mathematically, amountOut creates an asymptote and never reaches reserveOut,
        // but with decimal rounding or huge inputs, we must ensure we don't drain the pool completely.
        if (amountOut >= reserveOut)
            throw new InvalidOperationException("Insufficient liquidity for this trade.");
            
        // --- STEP 3: Calculate Metrics (Slippage) ---
        decimal spotPrice = GetSpotPrice(isTokenAtoB);
        decimal effectivePrice = amountOut / amountIn; // The real price user got (Output / Input)
        
        // Slippage is the percentage difference between the Ideal Price (Spot) and Real Price (Effective).
        // Positive slippage means the user got a worse price due to trade size.
        decimal slippage = (spotPrice - effectivePrice) / spotPrice;

        // --- STEP 4: Update State ---
        // The pool now has MORE of the input token and LESS of the output token.
        if (isTokenAtoB)
        {
            ReserveTokenA += amountIn;  // Note: We add the full amount (including fee) to reserves
            ReserveTokenB -= amountOut;
        }
        else
        {
            ReserveTokenB += amountIn;
            ReserveTokenA -= amountOut;
        }

        return new SwapResult
        {
            AmountIn = amountIn,
            AmountOut = amountOut,
            StartReserveA = isTokenAtoB ? reserveIn : reserveOut,
            StartReserveB = isTokenAtoB ? reserveOut : reserveIn,
            EndReserveA = ReserveTokenA,
            EndReserveB = ReserveTokenB,
            SpotPrice = spotPrice,
            EffectivePrice = effectivePrice,
            SlippagePercent = slippage * 100 
        };
    }
}