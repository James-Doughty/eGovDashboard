namespace Model.Encryption.Configuration
{
    public class EncryptionSettings
    {
        public bool? Encrypted { get; set; }
        public string? EncryptService { get; set; }
        public string? DecryptService { get; set; }
    }
}
