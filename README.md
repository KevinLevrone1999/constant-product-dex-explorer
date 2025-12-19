# Constant-Product DEX Explorer

This project implements a simplified **Constant-Product Automated Market Maker (AMM)** simulator in C#. It demonstrates how token swaps, pricing, and slippage work in decentralized exchanges like **Uniswap V2**.

##  Context 

### What is a DEX?
A **Decentralized Exchange (DEX)** allows users to trade cryptocurrencies directly with each other (peer-to-peer) without an intermediary like a bank or a centralized exchange.

### How Uniswap V2 works?
Unlike traditional exchanges that use an "Order Book" to match buyers and sellers, Uniswap V2 uses **Liquidity Pools**.
* **Liquidity Providers (LPs)** deposit pairs of tokens into a smart contract.
* **Traders** swap against this pool.
* **Prices** are determined automatically by a mathematical formula, ensuring liquidity is always available at *some* price.

---

##  Formulas Used

The simulation core is based on the **Constant Product Formula**.
*Source: [Uniswap V2 Whitepaper](https://uniswap.org/whitepaper.pdf) (Section 2.1)*

The invariant formula is:
$$x \cdot y = k$$

Where:
* **x**: Reserve of Token A
* **y**: Reserve of Token B
* **k**: Constant value (must remain unchanged during the swap, excluding fees)

### 1. Fee Calculation
Uniswap V2 charges a **0.3% fee** on trades, which is added to the reserves to reward liquidity providers.

$$AmountIn_{net} = AmountIn \times (1 - 0.003)$$

### 2. Output Calculation
To calculate how much output ($dy$) a user receives for a given input ($dx$), we derive from $xy=k$:

$$AmountOut = \frac{ReserveOut \times AmountIn_{net}}{ReserveIn + AmountIn_{net}}$$

### 3. Slippage
Slippage is the difference between the expected price (Spot Price) and the actual executed price (Effective Price).

$$Slippage(\%) = \frac{SpotPrice - EffectivePrice}{SpotPrice} \times 100$$

---

## Scenario Results

**Initial Pool State:** 100 ETH | 200,000 USDT
**Implied Spot Price:** 2,000 USDT/ETH

| Scenario | Input | Output (Received) | Effective Price | Slippage |
| :--- | :--- | :--- | :--- | :--- |
| **1. Small Swap** (~1% of pool) | 1.00 ETH | **1,974.32 USDT** | 1,974.32 | **1.28%** |
| **2. Medium Swap** (~10% of pool) | 10.00 ETH | **18,132.22 USDT** | 1,813.22 | **9.34%** |
| **3. Large Swap** (~50% of pool) | 50.00 ETH | **66,533.20 USDT** | 1,330.66 | **33.47%** |

---

## Conclusions

Based on the simulation data, we observe the fundamental properties of AMMs:

1.  **Exponential Slippage:** Slippage does not grow linearly.
    * A **1%** trade results in **~1.3%** slippage.
    * A **50%** trade results in **~33.5%** slippage.
      This demonstrates the high cost of large trades relative to liquidity depth.

2.  **Liquidity is Key:** For the price to remain stable, the pool must be significantly larger than the trade size. Even a "medium" trade of 10 ETH caused a nearly 10% price drop in this scenario.

3.  **Asymptotic Behavior:** The formula $x \cdot y = k$ ensures the pool can never be fully drained of one token. As reserves of the output token decrease, the price approaches infinity, making it prohibitively expensive to buy the last tokens.

---

## How to Run

Since this is a .NET console application, you need the **.NET SDK** installed to run it.

### 1. Prerequisites
Ensure you have [.NET SDK 8.0](https://dotnet.microsoft.com/download) installed.

### 2. Run the Simulation
Open your terminal in the project root folder and execute:

```bash
dotnet run --project ConstantProductDexExplorer
```

### 3. Run the Unit tests

```bash
dotnet test
```
