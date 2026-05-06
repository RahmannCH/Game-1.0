using Godot;
using System;

namespace PalmOilSim.Core
{
    /// <summary>Simulation clock. 1 real second = TimeScale simulation hours.</summary>
    public partial class GameClock : Node
    {
        public static GameClock Instance { get; private set; } = null!;

        [Export] public float TimeScale = 1.0f;

        public double ElapsedHours { get; private set; } = 0.0;
        public int    CurrentDay   => (int)(ElapsedHours / 24.0) + 1;
        public int    CurrentYear  => (int)(ElapsedHours / 8760.0) + 1;

        // Time-of-day helpers
        public float HourOfDay     => (float)(ElapsedHours % 24.0);
        public bool  IsNight       => HourOfDay < 6f || HourOfDay >= 18f;

        public override void _Ready()
        {
            Instance = this;
        }

        public override void _Process(double delta)
        {
            ElapsedHours += delta * TimeScale;
        }

        /// <summary>Returns true if durationHours has passed since startHours.</summary>
        public bool HasElapsed(double startHours, double durationHours)
            => (ElapsedHours - startHours) >= durationHours;

        /// <summary>Remaining hours before deadline is reached.</summary>
        public double HoursRemaining(double startHours, double durationHours)
            => Math.Max(0.0, durationHours - (ElapsedHours - startHours));

        /// <summary>Elapsed hours since a given timestamp.</summary>
        public double HoursSince(double startHours)
            => ElapsedHours - startHours;
    }
}
