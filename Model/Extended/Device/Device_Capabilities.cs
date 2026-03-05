using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Device_Capabilities
    {
        [JsonProperty("screenDimensionX")]
        public string? ScreenDimensionX { get; set; }
        [JsonProperty("screenDimensionY")]
        public string? ScreenDimensionY { get; set; }
        [JsonProperty("pinPad")]
        public bool? PinPad { get; set; }
        [JsonProperty("msr")]
        public bool? MSR { get; set; }
        [JsonProperty("emv")]
        public bool? EMV { get; set; }
        [JsonProperty("nfc")]
        public bool? NFC { get; set; }
        [JsonProperty("signature")]
        public bool? Signature { get; set; }
        [JsonProperty("printer")]
        public bool? Printer { get; set; }
    }
}
