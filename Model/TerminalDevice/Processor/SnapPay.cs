using System;
using System.Collections.Generic;
using System.Text;

namespace Model.TerminalDevice.Processor
{
    public class SnapPay
    {
        public string? baseURL { get; set; }
        public string? merchantId { get; set; }
        public string? authorization { get; set; }
        public string? apiAuthorization { get; set; }
        public int? Account_ID { get; set; }
    }
}
