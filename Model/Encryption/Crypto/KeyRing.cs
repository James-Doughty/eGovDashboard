namespace Model.Encryption
{
    public class KeyRing
    {
        public string KeyPrefix { get; set; } = "EGOV";
        [Newtonsoft.Json.JsonProperty("KeyRing")]
        public IList<Model.Encryption.KeyRingEntry> KeyRingEntries { get; set; } = new List<Model.Encryption.KeyRingEntry>();
    }
}
