namespace ConstantProductDexExplorer.Models;

public class SwapResult
{ 
        public decimal AmountIn { get; set; }
        public decimal AmountOut { get; set; }
        
        // Reserves before the trade
        public decimal StartReserveA { get; set; }
        public decimal StartReserveB { get; set; }
        
        // Reserves after the trade
        public decimal EndReserveA { get; set; }
        public decimal EndReserveB { get; set; }
        
        // Metrics
        public decimal SpotPrice { get; set; }
        public decimal EffectivePrice { get; set; }
        public decimal SlippagePercent { get; set; }
}