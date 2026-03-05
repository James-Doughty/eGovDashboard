using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Read_Manual
    {
        [JsonProperty("deviceSession")]
        public Session? Device_Session { get; set; }
        [JsonProperty("hsn")]
        public string? HSN { get; set; }
        [JsonProperty("amount")]
        public int Amount { get; set; }
        [JsonProperty("includeSignature")]
        public bool? IncludeSignature { get; set; } = false;
        [JsonProperty("gzipSignature")]
        public bool? GzipSignature { get; set; }
        [JsonProperty("signatureDimensions")]
        public string? SignatureDimensions { get; set; }
        [JsonProperty("signatureImageType")]
        public string? SignatureImageType { get; set; }
        [JsonProperty("signatureFormat")]
        public string? SignatureFormat { get; set; }
        [JsonProperty("beep")]
        public bool? Beep { get; set; }
        [JsonProperty("includeExpirationDate")]
        public bool? IncludeExpirationDate { get; set; }

    }
}
