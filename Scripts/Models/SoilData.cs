using System.Text.Json.Serialization;

namespace PalmOilSim.Models
{
    public enum SoilType { Mineral, Swamp }

    public class SoilData
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "mineral";

        [JsonPropertyName("cost_per_ha")]
        public float CostPerHa { get; set; } = 45000f;

        [JsonPropertyName("drainage_required")]
        public bool DrainageRequired { get; set; } = false;

        [JsonPropertyName("ganoderma_modifier")]
        public float GanodermaModifier { get; set; } = 1.0f;

        [JsonPropertyName("productivity_bonus")]
        public float ProductivityBonus { get; set; } = 0.0f;

        // Runtime state (not serialized to JSON)
        [JsonIgnore] public bool DrainageReady { get; set; } = false;
        [JsonIgnore] public bool MacroDrainageBuilt { get; set; } = false;
        [JsonIgnore] public bool MicroDrainageBuilt { get; set; } = false;

        [JsonIgnore]
        public bool IsReadyForPlanting =>
            !DrainageRequired || (MacroDrainageBuilt && MicroDrainageBuilt);

        [JsonIgnore]
        public float WaterloggingRisk =>
            DrainageRequired && !IsReadyForPlanting ? 0.35f : 0.0f;
    }
}
