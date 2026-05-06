using Godot;

namespace PalmOilSim.Core.Audio
{
    /// <summary>
    /// Temporary audio placeholder manager.
    /// Uses logs as fallback until final foley/ambience assets are integrated.
    /// </summary>
    public partial class AudioManager : Node
    {
        public override void _Ready()
        {
            GD.Print("[AudioManager] Placeholder mode active. No audio assets loaded yet.");
        }

        public void PlayEgrekSlice()
        {
            GD.Print("[SFX Placeholder] Egrek slicing sound triggered.");
        }

        public void PlayDodosThud()
        {
            GD.Print("[SFX Placeholder] Dodos metal thud triggered.");
        }

        public void PlayAmbienceLayer(string layerName)
        {
            GD.Print($"[BGM Placeholder] Ambience layer requested: {layerName}");
        }
    }
}
