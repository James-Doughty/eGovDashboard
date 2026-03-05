
using System;
using System.Collections.Generic;

namespace Model
{
    public class Iotp_Transaction_Detail_Result
    {
        //Property for database column id
        [Newtonsoft.Json.JsonProperty("id")]
        public decimal? Id { get; set; }
        //Property for database column Iotp_Transaction
        [Newtonsoft.Json.JsonProperty("iotp_Transaction")]
        public Iotp_Transaction_Detail_Result_Iotp_Transaction? Iotp_Transaction { get; set; }
        //Property for database column Iotp_Transaction_Detail_Card
        [Newtonsoft.Json.JsonProperty("iotp_Transaction_Detail_Card")]
        public IList<Iotp_Transaction_Detail_Result_Iotp_Transaction_Detail_Card>? Iotp_Transaction_Detail_Card { get; set; }
        //Property for database column Iotp_Transaction_Detail_Ach
        [Newtonsoft.Json.JsonProperty("iotp_Transaction_Detail_Ach")]
        public IList<Iotp_Transaction_Detail_Result_Iotp_Transaction_Detail_Ach>? Iotp_Transaction_Detail_Ach { get; set; }
        //Property for database column Iotp_Customer
        [Newtonsoft.Json.JsonProperty("iotp_Customer")]
        public Iotp_Transaction_Detail_Result_Iotp_Customer? Iotp_Customer { get; set; }
        //Property for database column Iotp_Result
        [Newtonsoft.Json.JsonProperty("iotp_Result")]
        public Iotp_Transaction_Detail_Result_Iotp_Result? Iotp_Result { get; set; }
        //Property for database column IOTP_Trans_History
        [Newtonsoft.Json.JsonProperty("iotp_Trans_History")]
        public IList<Iotp_Transaction_Detail_Result_Iotp_Trans_History>? Iotp_Trans_History { get; set; }
        [Newtonsoft.Json.JsonProperty("iotp_Trans_Refund")]
        public IList<Iotp_Transaction_Detail_Result_IOTP_Trans_Refund>? Iotp_Trans_Refund { get; set; }
        [Newtonsoft.Json.JsonProperty("merchant_Terminal_Split")]
        public IList<Iotp_Transaction_Detail_Result_Merchant_Terminal_Split>? Merchant_Terminal_Split { get; set; }
        [Newtonsoft.Json.JsonProperty("oasis")]
        public IList<Iotp_Transaction_Detail_Result_Oasis>? Oasis { get; set; }
        [Newtonsoft.Json.JsonProperty("comment")]
        public IList<Iotp_Transaction_Detail_Result_Comment>? Comment { get; set; }

        public Iotp_Transaction_Detail_Result(Iotp_Transaction_Detail iotp_Transaction_Detail)
        {
            try
            {
                if (iotp_Transaction_Detail != null)
                {
                    this.Id = iotp_Transaction_Detail.Id;

                    if (Extension.hasValue(iotp_Transaction_Detail.Iotp_Transaction) && iotp_Transaction_Detail.Iotp_Transaction != null)
                    {
                        this.Iotp_Transaction = Newtonsoft.Json.JsonConvert.DeserializeObject<Iotp_Transaction_Detail_Result_Iotp_Transaction>(iotp_Transaction_Detail.Iotp_Transaction);
                    }
                    if (Extension.hasValue(iotp_Transaction_Detail.Iotp_Transaction_Detail_Card) && iotp_Transaction_Detail.Iotp_Transaction_Detail_Card != null)
                    {
                        this.Iotp_Transaction_Detail_Card = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Iotp_Transaction_Detail_Result_Iotp_Transaction_Detail_Card>>(iotp_Transaction_Detail.Iotp_Transaction_Detail_Card);
                    }
                    if (Extension.hasValue(iotp_Transaction_Detail.Iotp_Transaction_Detail_Ach) && iotp_Transaction_Detail.Iotp_Transaction_Detail_Ach != null)
                    {
                        this.Iotp_Transaction_Detail_Ach = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Iotp_Transaction_Detail_Result_Iotp_Transaction_Detail_Ach>>(iotp_Transaction_Detail.Iotp_Transaction_Detail_Ach);
                    }
                    if (Extension.hasValue(iotp_Transaction_Detail.Iotp_Customer) && iotp_Transaction_Detail.Iotp_Customer != null)
                    {
                        this.Iotp_Customer = Newtonsoft.Json.JsonConvert.DeserializeObject<Iotp_Transaction_Detail_Result_Iotp_Customer>(iotp_Transaction_Detail.Iotp_Customer);
                    }
                    if (Extension.hasValue(iotp_Transaction_Detail.Iotp_Trans_History) && iotp_Transaction_Detail.Iotp_Trans_History != null)
                    {
                        this.Iotp_Trans_History = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Iotp_Transaction_Detail_Result_Iotp_Trans_History>>(iotp_Transaction_Detail.Iotp_Trans_History);
                    }
                    if (Extension.hasValue(iotp_Transaction_Detail.Iotp_Trans_Refund) && iotp_Transaction_Detail.Iotp_Trans_Refund != null)
                    {
                        this.Iotp_Trans_Refund = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Iotp_Transaction_Detail_Result_IOTP_Trans_Refund>>(iotp_Transaction_Detail.Iotp_Trans_Refund);
                    }
                    if (Extension.hasValue(iotp_Transaction_Detail.Merchant_Terminal_Split) && iotp_Transaction_Detail.Merchant_Terminal_Split != null)
                    {
                        this.Merchant_Terminal_Split = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Iotp_Transaction_Detail_Result_Merchant_Terminal_Split>>(iotp_Transaction_Detail.Merchant_Terminal_Split);
                    }
                    if (Extension.hasValue(iotp_Transaction_Detail.Oasis) && iotp_Transaction_Detail.Oasis != null)
                    {
                        this.Oasis = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Iotp_Transaction_Detail_Result_Oasis>>(iotp_Transaction_Detail.Oasis);
                    }
                    if (Extension.hasValue(iotp_Transaction_Detail.Comments) && iotp_Transaction_Detail.Comments != null)
                    {
                        this.Comment = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Iotp_Transaction_Detail_Result_Comment>>(iotp_Transaction_Detail.Comments);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }




    }
}
