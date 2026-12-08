namespace BlackHoleUniverse.Storage
{
    public class CheckpointState
    {
        public long Tick { get; set; }

        public double UniverseAge { get; set; }

        public ulong RandomState { get; set; }

        public DateTime SavedAtUtc { get; set; }

        public string Status { get; set; } = "Running";

        /// <summary>Tam evren durumunun JSON kopyasi.</summary>
        public string WorldJson { get; set; } = "";
    }
}
