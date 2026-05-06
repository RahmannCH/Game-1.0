using System.Text.Json.Serialization;

namespace PalmOilSim.Models
{
    public enum PlantStateName
    {
        PreNursery, MainNursery, Vegetative, Productive, PathogenInfected, Deceased
    }

    public class PlantData
    {
        public int    Id               { get; set; }
        public int    Row              { get; set; }
        public int    Col              { get; set; }
        public string VarietyId        { get; set; } = "dxp_deli";

        // Growth
        public float  GrowthModifier   { get; set; } = 1.0f;
        public double AgeHours         { get; set; } = 0.0;
        public double PlantedAtHour    { get; set; } = 0.0;

        // Nutrients (0–1 scale)
        public float  NLevel           { get; set; } = 0.8f;
        public float  PLevel           { get; set; } = 0.8f;
        public float  KLevel           { get; set; } = 0.8f;
        public float  MgLevel          { get; set; } = 0.8f;

        // Ganoderma
        public float  InfectionLevel   { get; set; } = 0.0f;
        public bool   IsIsolated       { get; set; } = false;

        // Harvest cycle
        public double LastHarvestHour  { get; set; } = -1.0;
        public bool   FruitReady       { get; set; } = false;
        public double FruitSetHour     { get; set; } = -1.0;

        // State
        public PlantStateName State    { get; set; } = PlantStateName.PreNursery;

        // Computed
        [JsonIgnore]
        public float NutrientScore =>
            NLevel * 0.35f + PLevel * 0.25f + KLevel * 0.30f + MgLevel * 0.10f;

        [JsonIgnore]
        public float AgeYears => (float)(AgeHours / 8760.0);

        [JsonIgnore]
        public bool IsAlive => State != PlantStateName.Deceased;
    }

    public class PlantVarietyConfig
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";
        [JsonPropertyName("nursery_duration_days")]
        public int NurseryDurationDays { get; set; } = 270;
        [JsonPropertyName("vegetative_duration_days")]
        public int VegetativeDurationDays { get; set; } = 1095;
        [JsonPropertyName("productive_duration_days")]
        public int ProductiveDurationDays { get; set; } = 7300;
        [JsonPropertyName("max_tbs_yield_kg")]
        public float MaxTbsYieldKg { get; set; } = 25.0f;
        [JsonPropertyName("ganoderma_resistance")]
        public float GanodermaResistance { get; set; } = 0.4f;
    }
}
