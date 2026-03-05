using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Device_Read_Manual
    {
        [JsonProperty("deviceSession")]
        public Device_Session? Device_Session { get; set; }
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
        [JsonProperty("includeAmountDisplay")]
        public bool? IncludeAmountDisplay { get; set; } = false;
        [JsonProperty("signatureFormat")]
        public string? SignatureFormat { get; set; }
        [JsonProperty("beep")]
        public bool? Beep { get; set; }
        [JsonProperty("includeExpirationDate")]
        public bool? IncludeExpirationDate { get; set; }

    }
}
