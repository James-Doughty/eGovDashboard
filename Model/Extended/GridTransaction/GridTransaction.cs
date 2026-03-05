using Model;
using System.Collections.Generic;

namespace Model
{
    public partial class GridTransaction
    {
        [Newtonsoft.Json.JsonProperty("iotp_Transaction")]
        public GridTransaction_Iotp_Transaction? Iotp_Transaction
        {
            get
            {
                if (Extension.hasValue(Iotp_Transaction_Json) && Iotp_Transaction_Json != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<GridTransaction_Iotp_Transaction>(Iotp_Transaction_Json);
                }
                return null;
            }
        }

        [Newtonsoft.Json.JsonProperty("iotp_Transaction_Detail_Card")]
        public IList<GridTransaction_Iotp_Transaction_Detail_Card>? Iotp_Transaction_Detail_Card
        {
            get
            {
                if (Extension.hasValue(Iotp_Transaction_Detail_Card_Json) && Iotp_Transaction_Detail_Card_Json != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<GridTransaction_Iotp_Transaction_Detail_Card>>(Iotp_Transaction_Detail_Card_Json);
                }
                return null;
            }
        }

        [Newtonsoft.Json.JsonProperty("iotp_Transaction_Detail_Ach")]
        public IList<GridTransaction_Iotp_Transaction_Detail_Ach>? Iotp_Transaction_Detail_Ach
        {
            get
            {
                if (Extension.hasValue(Iotp_Transaction_Detail_Ach_Json) && Iotp_Transaction_Detail_Ach_Json != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<GridTransaction_Iotp_Transaction_Detail_Ach>>(Iotp_Transaction_Detail_Ach_Json); ;
                }
                return null;
            }
        }

        [Newtonsoft.Json.JsonProperty("iotp_Customer")]
        public GridTransaction_Iotp_Customer? Iotp_Customer
        {
            get
            {
                if (Extension.hasValue(Iotp_Customer_Json) && Iotp_Customer_Json != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<GridTransaction_Iotp_Customer>(Iotp_Customer_Json); ;
                }
                return null;
            }
        }

        [Newtonsoft.Json.JsonProperty("iotp_Trans_History")]
        public IList<GridTransaction_Iotp_Trans_History>? Iotp_Trans_History
        {
            get
            {
                if (Extension.hasValue(Iotp_Trans_History_Json) && Iotp_Trans_History_Json != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<GridTransaction_Iotp_Trans_History>>(Iotp_Trans_History_Json); ;
                }
                return null;
            }
        }

        [Newtonsoft.Json.JsonProperty("iotp_Trans_Refund")]
        public IList<GridTransaction_IOTP_Trans_Refund>? Iotp_Trans_Refund
        {
            get
            {
                if (Extension.hasValue(Iotp_Trans_Refund_Json) && Iotp_Trans_Refund_Json != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<GridTransaction_IOTP_Trans_Refund>>(Iotp_Trans_Refund_Json); ;
                }
                return null;
            }
        }

        [Newtonsoft.Json.JsonProperty("iotp_Trans_Void")]
        public IList<GridTransaction_IOTP_Trans_Void>? Iotp_Trans_Void
        {
            get
            {
                if (Extension.hasValue(Iotp_Trans_Void_Json) && Iotp_Trans_Void_Json != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<GridTransaction_IOTP_Trans_Void>>(Iotp_Trans_Void_Json); ;
                }
                return null;
            }
        }

        [Newtonsoft.Json.JsonProperty("merchant_Terminal_Split")]
        public IList<GridTransaction_Merchant_Terminal_Split>? Merchant_Terminal_Split
        {
            get
            {
                if (Extension.hasValue(Merchant_Terminal_Split_Json) && Merchant_Terminal_Split_Json != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<GridTransaction_Merchant_Terminal_Split>>(Merchant_Terminal_Split_Json); ;
                }
                return null;
            }
        }

        [Newtonsoft.Json.JsonProperty("oasis")]
        public IList<GridTransaction_Oasis>? Oasis
        {
            get
            {
                if (Extension.hasValue(Oasis_Json) && Oasis_Json != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<GridTransaction_Oasis>>(Oasis_Json); ;
                }
                return null;
            }
        }

        [Newtonsoft.Json.JsonProperty("comment")]
        public IList<GridTransaction_Comment>? Comment
        {
            get
            {
                if (Extension.hasValue(Comments_Json) && Comments_Json != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<GridTransaction_Comment>>(Comments_Json); ;
                }
                return null;
            }
        }
    }
}