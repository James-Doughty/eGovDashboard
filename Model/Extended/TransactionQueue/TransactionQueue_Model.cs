using Model.ReportViewer;
using System;
using System.Collections.Generic;
namespace Model.Extended.TransactionQueue
{
    public partial class Transaction_Queue
    {
        //Property for database column Id
        [Newtonsoft.Json.JsonIgnore()]
        public int? Id { get; set; }

        [Newtonsoft.Json.JsonProperty("gridTransaction")]
        public GridTransaction GridTransaction
        {
            get
            {
                return new GridTransaction()
                {
                    Id = Id,
                    Comments_Json = Comments_Json,
                    Iotp_Customer_Json = Iotp_Customer_Json,
                    Iotp_Transaction_Detail_Ach_Json = Iotp_Transaction_Detail_Ach_Json,
                    Iotp_Transaction_Json = Iotp_Transaction_Json,
                    Iotp_Transaction_Detail_Card_Json = Iotp_Transaction_Detail_Card_Json,
                    Iotp_Trans_History_Json = Iotp_Trans_History_Json,
                    Iotp_Trans_Refund_Json = Iotp_Trans_Refund_Json,
                    Merchant_Terminal_Split_Json = Merchant_Terminal_Split_Json,
                    Oasis_Json = Oasis_Json,
                    Rownum = 1,
                    Totalcount = 1,
                    Totalamount = Totalamount()
                };
            }
        }

        //Property for database column Iotp_Transaction_Id
        [Newtonsoft.Json.JsonIgnore()]
        public int? Iotp_Transaction_Id { get; set; }
        //Property for database column Connection_Ids
        [Newtonsoft.Json.JsonProperty("connection_Ids")]
        public string? Connection_Ids { get; set; }
        //Property for database column Amount
        [Newtonsoft.Json.JsonIgnore()]
        public decimal? Amount { get; set; }
        //Property for database column Iotp_Transaction_JSON
        [Newtonsoft.Json.JsonIgnore()]
        public string? Iotp_Transaction_Json { get; set; }
        //Property for database column Iotp_Transaction_Detail_Card_JSON
        [Newtonsoft.Json.JsonIgnore()]
        public string? Iotp_Transaction_Detail_Card_Json { get; set; }
        //Property for database column Iotp_Transaction_Detail_ACH_JSON
        [Newtonsoft.Json.JsonIgnore()]
        public string? Iotp_Transaction_Detail_Ach_Json { get; set; }
        //Property for database column Iotp_Customer_JSON
        [Newtonsoft.Json.JsonIgnore()]
        public string? Iotp_Customer_Json { get; set; }
        //Property for database column Iotp_Trans_History_JSON
        [Newtonsoft.Json.JsonIgnore()]
        public string? Iotp_Trans_History_Json { get; set; }
        //Property for database column Iotp_Trans_Refund_JSON
        [Newtonsoft.Json.JsonIgnore()]
        public string? Iotp_Trans_Refund_Json { get; set; }
        //Property for database column Merchant_Terminal_Split_JSON
        [Newtonsoft.Json.JsonIgnore()]
        public string? Merchant_Terminal_Split_Json { get; set; }
        //Property for database column Oasis_JSON
        [Newtonsoft.Json.JsonIgnore()]
        public string? Oasis_Json { get; set; }
        //Property for database column Comments_JSON
        [Newtonsoft.Json.JsonIgnore()]
        public string? Comments_Json { get; set; }

        private decimal? Totalamount()
        {
            if (Extension.hasValue(Iotp_Transaction_Json) && Iotp_Transaction_Json != null)
            {
                var iotp_Transaction = Newtonsoft.Json.JsonConvert.DeserializeObject<Iotp_Transaction_Detail_Result_Iotp_Transaction>(Iotp_Transaction_Json);
                if (iotp_Transaction != null)
                {
                    return iotp_Transaction.Amount;
                }
            }
            return 0;
        }
        public IList<string>? Connections {
            get
            {
                if (Extension.hasValue(Connection_Ids) && Connection_Ids != null)
                {
                    var connections = Newtonsoft.Json.JsonConvert.DeserializeObject<IList<Connection>>(Connection_Ids);
                    if (connections != null)
                    {
                        var connectionList = new List<string>();
                        foreach (var item in connections)
                        {
                            if (item.Connection_Id != null)
                            {
                                connectionList.Add(item.Connection_Id);
                            }
                        }
                        return connectionList;
                    }
                }
                return null;
            }
        }


    }
}
