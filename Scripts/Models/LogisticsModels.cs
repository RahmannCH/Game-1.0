using System.Text.Json.Serialization;

namespace PalmOilSim.Models
{
    public enum RouteType { Truck, Barge }

    public class LogisticsRoute
    {
        public int       RouteId        { get; set; }
        public int       BatchId        { get; set; }
        public RouteType Type           { get; set; }
        public float     DistanceKm     { get; set; }
        public float     BaseEtaHours   { get; set; }
        public float     ActualEtaHours { get; set; }
        public float     CostRp         { get; set; }
        public float     WeatherDelay   { get; set; }
        public string    Destination    { get; set; } = "PKS";
        public bool      IsBlocked      { get; set; } = false;
        public bool      PlasmaBlocked  { get; set; } = false;
    }

    public class LogisticsConfig
    {
        [JsonPropertyName("tbs_degradation_hours")]
        public float TbsDegradationHours { get; set; } = 48f;

        [JsonPropertyName("truck")]
        public VehicleConfig Truck { get; set; } = new();

        [JsonPropertyName("barge")]
        public VehicleConfig Barge { get; set; } = new();
    }

    public class VehicleConfig
    {
        [JsonPropertyName("speed_kmh")]
        public float SpeedKmh { get; set; }

        [JsonPropertyName("cost_per_km")]
        public float CostPerKm { get; set; }

        [JsonPropertyName("weather_delay_multiplier")]
        public float WeatherDelayMultiplier { get; set; } = 1.0f;
    }

    public class MacroeconomicData
    {
        [JsonPropertyName("cpo_base_price_usd")]
        public float CpoBasePriceUsd { get; set; } = 850f;

        [JsonPropertyName("indeks_k_min")]
        public float IndeksKMin { get; set; } = 91.0f;

        [JsonPropertyName("indeks_k_max")]
        public float IndeksKMax { get; set; } = 92.17f;

        [JsonPropertyName("middleman_fraud_rate_min")]
        public float FraudMin { get; set; } = 0.03f;

        [JsonPropertyName("middleman_fraud_rate_max")]
        public float FraudMax { get; set; } = 0.085f;

        [JsonPropertyName("price_volatility_factor")]
        public float Volatility { get; set; } = 0.035f;
    }
}
