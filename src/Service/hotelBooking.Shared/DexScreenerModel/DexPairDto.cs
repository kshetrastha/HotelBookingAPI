using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace hotelBooking.Shared.DexScreenerModel
{
    public sealed class DexPairDto
    {
        [JsonPropertyName("chainId")]
        public string? ChainId { get; set; }

        [JsonPropertyName("dexId")]
        public string? DexId { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }

        [JsonPropertyName("pairAddress")]
        public string? PairAddress { get; set; }

        [JsonPropertyName("baseToken")]
        public DexTokenDto? BaseToken { get; set; }

        [JsonPropertyName("quoteToken")]
        public DexTokenDto? QuoteToken { get; set; }

        [JsonPropertyName("priceNative")]
        public string? PriceNative { get; set; }

        [JsonPropertyName("priceUsd")]
        public string? PriceUsd { get; set; }

        [JsonPropertyName("txns")]
        public DexPairTxnsDto? Txns { get; set; }

        [JsonPropertyName("volume")]
        public DexPairVolumeDto? Volume { get; set; }

        [JsonPropertyName("liquidity")]
        public DexPairLiquidityDto? Liquidity { get; set; }

        [JsonPropertyName("fdv")]
        public decimal? Fdv { get; set; }

        [JsonPropertyName("pairCreatedAt")]
        public long? PairCreatedAt { get; set; }
    }

    public sealed class DexTokenDto
    {
        [JsonPropertyName("address")]
        public string? Address { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        [JsonPropertyName("decimals")]
        public int? Decimals { get; set; }
    }

    public sealed class DexPairTxnsDto
    {
        [JsonPropertyName("m5")]
        public DexTxnSummaryDto? M5 { get; set; }

        [JsonPropertyName("h1")]
        public DexTxnSummaryDto? H1 { get; set; }

        [JsonPropertyName("h6")]
        public DexTxnSummaryDto? H6 { get; set; }

        [JsonPropertyName("h24")]
        public DexTxnSummaryDto? H24 { get; set; }
    }

    public sealed class DexTxnSummaryDto
    {
        [JsonPropertyName("buys")]
        public int? Buys { get; set; }

        [JsonPropertyName("sells")]
        public int? Sells { get; set; }
    }

    public sealed class DexPairVolumeDto
    {
        [JsonPropertyName("m5")]
        public decimal? M5 { get; set; }

        [JsonPropertyName("h1")]
        public decimal? H1 { get; set; }

        [JsonPropertyName("h6")]
        public decimal? H6 { get; set; }

        [JsonPropertyName("h24")]
        public decimal? H24 { get; set; }
    }

    public sealed class DexPairLiquidityDto
    {
        [JsonPropertyName("usd")]
        public decimal? Usd { get; set; }

        [JsonPropertyName("base")]
        public decimal? Base { get; set; }

        [JsonPropertyName("quote")]
        public decimal? Quote { get; set; }
    }
}
