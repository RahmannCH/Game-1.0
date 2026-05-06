using System.Text.Json.Serialization;

namespace PalmOilSim.Models
{
    public enum TBSState { InField, InTransit, Delivered, Degraded }
    public enum HarvestTool { Dodos, Egrek }

    /// <summary>
    /// Represents one harvested Fresh Fruit Bunch batch.
    /// Contains the 48-hour degradation timer and quality tracking.
    /// </summary>
    public class TBSBatch
    {
        public int       BatchId        { get; set; }
        public int       SourcePlantId  { get; set; }
        public float     WeightKg       { get; set; }
        public int       Fraksi         { get; set; }  // 0–4
        public TBSState  State          { get; set; } = TBSState.InField;
        public HarvestTool ToolUsed     { get; set; } = HarvestTool.Dodos;
        public double    HarvestHour    { get; set; }  // GameClock.ElapsedHours at harvest
        public string    Destination    { get; set; } = "";  // "PKS" or "RAM"
        public float     GrossRevenue   { get; set; }
        public float     NetRevenue     { get; set; }
        public bool      FraudApplied   { get; set; } = false;

        [JsonIgnore] public const double DegradationHours = 48.0;

        [JsonIgnore]
        public float QualityFactor => Fraksi switch
        {
            0 => 0.00f,  // Rejected
            1 => 0.80f,
            2 => 1.00f,  // Optimal
            3 => 0.90f,
            4 => 0.50f,
            _ => 0.00f
        };

        [JsonIgnore]
        public float ToolPenalty => ToolUsed == HarvestTool.Dodos ? 0.0f : 0.0f;
        // Dodos on tall tree or Egrek on young tree = -0.2 applied externally

        public bool IsDegraded(double currentHours)
            => State != TBSState.Delivered && (currentHours - HarvestHour) >= DegradationHours;

        public double HoursRemaining(double currentHours)
            => System.Math.Max(0, DegradationHours - (currentHours - HarvestHour));

        public float CountdownNormalized(double currentHours)
            => (float)(HoursRemaining(currentHours) / DegradationHours);
    }
}
