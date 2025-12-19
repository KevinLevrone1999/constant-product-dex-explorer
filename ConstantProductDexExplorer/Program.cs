using ConstantProductDexExplorer.Services;

namespace ConstantProductDexExplorer;

class Program
{
    // The Entry Point of the application.
    // Responsibilities:
    // 1. Define configuration (Initial pool state).
    // 2. Orchestrate scenarios (Simulate different trade sizes).
    // 3. Handle global errors.
    static void Main(string[] args)
    {
        Console.WriteLine("=== Task 1: Constant-Product DEX Explorer ===\n");

        // Initial Configuration:
        // We simulate a pool with 100 ETH and 200,000 USDT.
        // This implies 1 ETH = 2000 USDT.
        decimal initialEth = 100m;
        decimal initialUsdt = 200_000m;
        decimal fee = 0.003m; // 0.3% standard fee

        try 
        {
            Console.WriteLine($"Initial Pool: {initialEth} ETH | {initialUsdt} USDT");
            if (initialEth > 0)
                Console.WriteLine($"Implied Price: {initialUsdt / initialEth:F2} USDT per ETH");
            Console.WriteLine(new string('-', 50) + "\n");

            // Scenario 1: A very small trade relative to liquidity (Low Slippage expected)
            RunScenario("1. Small Swap (1 ETH ~ 1% of pool)", 
                inputAmount: 1m, resA: initialEth, resB: initialUsdt, fee: fee);

            // Scenario 2: A significant trade (Noticeable Slippage)
            RunScenario("2. Medium Swap (10 ETH ~ 10% of pool)", 
                inputAmount: 10m, resA: initialEth, resB: initialUsdt, fee: fee);

            // Scenario 3: A massive trade (High Slippage, very expensive)
            RunScenario("3. Large Swap (50 ETH ~ 50% of pool)", 
                inputAmount: 50m, resA: initialEth, resB: initialUsdt, fee: fee);
            
            // Scenario 4 (Uncomment to test validation): Negative input
            // RunScenario("4. Invalid Swap", -5m, initialEth, initialUsdt, fee);
        }
        catch (Exception ex)
        {
            // Global catch block prevents the application from crashing unexpectedly.
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nCRITICAL APP ERROR: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    /// <summary>
    /// Helper method to run a specific simulation scenario.
    /// It creates a FRESH instance of the pool for each scenario to ensure 
    /// we are comparing trades against the same initial starting conditions.
    /// </summary>
    static void RunScenario(string title, decimal inputAmount, decimal resA, decimal resB, decimal fee)
    {
        Console.WriteLine(title);

        try
        {
            // Instantiate the service (The "Engine")
            var pool = new LiquidityPool(resA, resB, fee);
            
            // Execute the action
            var result = pool.Swap(inputAmount, isTokenAtoB: true);

            // Visualize the results
            Console.WriteLine($"Input:         {result.AmountIn:F4} ETH");
            Console.WriteLine($"Output:        {result.AmountOut:F2} USDT");
            Console.WriteLine($"Spot Price:    {result.SpotPrice:F2} (Ideal Price)");
            Console.WriteLine($"Effect. Price: {result.EffectivePrice:F2} (Real Price)");
            
            Console.Write("Slippage:      ");
            // Color-code slippage to highlight risk
            Console.ForegroundColor = result.SlippagePercent switch
            {
                > 5.0m => ConsoleColor.Red,    // High risk
                > 1.0m => ConsoleColor.Yellow, // Moderate risk
                _ => ConsoleColor.Green        // Low risk
            };
            Console.WriteLine($"{result.SlippagePercent:F4}%");
            Console.ResetColor();
            
            Console.WriteLine($"New Reserves:  {result.EndReserveA:F2} ETH | {result.EndReserveB:F2} USDT");
        }
        // Specific error handling for business logic violations
        catch (ArgumentOutOfRangeException ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[Validation Error]: {ex.Message}");
            Console.ResetColor();
        }
        catch (ArgumentException ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[Config Error]: {ex.Message}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Unexpected Error]: {ex.Message}");
            Console.ResetColor();
        }
        finally
        {
            Console.WriteLine("---------------------------------------------------\n");
        }
    }
}