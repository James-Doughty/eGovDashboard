using Microsoft.Extensions.Options;
using Model.Iotp_Processor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer.IotpProcessor
{
    public class BaselinePurchase
    {
        private readonly IRevenue_Split revenue_Split;
        private readonly BusinessObjectLayer.Payment_Processor.ICard_Connect card_Connect;
        private readonly BusinessObjectLayer.Payment_Processor.Snap_Pay snap_Pay;
        private readonly BusinessObjectLayer.IotpProcessor.IFile file;
        private readonly IOptions<Model.Iotp_Processor.Configuration.PathSettings> pathSettings;

        public BaselinePurchase(IRevenue_Split revenue_Split,
            BusinessObjectLayer.Payment_Processor.ICard_Connect card_Connect,
            BusinessObjectLayer.Payment_Processor.Snap_Pay snap_Pay,
            BusinessObjectLayer.IotpProcessor.IFile file,
            IOptions<Model.Iotp_Processor.Configuration.PathSettings> pathSettings)
        {
            this.revenue_Split = revenue_Split;
            this.card_Connect = card_Connect;
            this.snap_Pay = snap_Pay;
            this.file = file;
            this.pathSettings = pathSettings;
        }

        public async Task<Model.Iotp_Processor.Payment_Responses?> Purchase(Model.Iotp_Processor.Schema.Iotp iotp)
        {
            if (iotp.Payment != null)
            {
                if (iotp.Payment.IsCreditCard)
                {
                    var response = await Credit_Card(iotp);
                    if (response != null)
                    {
                        
                        return response;
                    }
                }
                else if (iotp.Payment.IsACHWeb)
                {
                }
                else if (iotp.Payment.IsACHPPD)
                {

                }
                SaveTransactionInQueue(iotp);
            }
            return null;
        }

        private void SaveTransactionInQueue(Model.Iotp_Processor.Schema.Iotp iotp)
        {
            string data = "";
            if (this.pathSettings?.Value?.SQLQueue?.FileType == "xml")
            { 

            }
            this.file.storeTransaction_Queue(iotp?.IOTPTransId,data);
        }

        private async Task<Model.Iotp_Processor.Payment_Responses> Credit_Card(Model.Iotp_Processor.Schema.Iotp iotp)
        {
            Model.Iotp_Processor.Payment_Responses payment_Responses = new Model.Iotp_Processor.Payment_Responses
            {
                iotp = iotp
            };
            if (iotp.Payment?.Card?.Token == null)
            {
                throw new IOTPException(ErrorCode.STO_CC_MISS_NUMBER);
            }

            if (iotp.Payment?.Card?.Token.Length > 2)
            {
                switch (iotp.Payment?.Card?.Token.Substring(1, 1))
                {
                    case "2":
                        iotp.Iotp_Brand = Model.Iotp_Processor.Iotp_Brand.MasterCard;
                        break;
                    case "3":
                        iotp.Iotp_Brand = Model.Iotp_Processor.Iotp_Brand.American_Express;
                        break;
                    case "4":
                        iotp.Iotp_Brand = Model.Iotp_Processor.Iotp_Brand.Visa;
                        break;
                    case "5":
                        iotp.Iotp_Brand = Model.Iotp_Processor.Iotp_Brand.MasterCard;
                        break;
                    case "6":
                        iotp.Iotp_Brand = Model.Iotp_Processor.Iotp_Brand.Discover;
                        break;
                }
            }

            var splits = this.revenue_Split.Split(iotp);
            foreach (var split in splits)
            {
                if (split.processor?.Card_Connect != null)
                {
                    var revenue = await this.card_Connect.Revenue(iotp, split);
                    revenue.processor = split.processor;
                    if (revenue != null)
                    {
                        payment_Responses.Response.Add(revenue);
                        if (revenue.Response_Status == Model.Credit_Card_Processor.CardPointe.ResponseStatus.Declined)
                        {
                            await Void_Declined_Credit_Card(payment_Responses.Response);
                            break;
                        }
                    }
                }
                else if (split.processor?.Snap_Pay != null)
                {
                    //var revenue = await this.snap_Pay.Process_Payment(iotp, split);
                    //if (revenue != null)
                    //{
                    //    responses.Add(revenue);
                    //}
                }
            }
            return payment_Responses;
        }

        private async Task Void_Declined_Credit_Card(IList<Model.Iotp_Processor.Payment_Response> responses)
        {
            foreach (var response in responses)
            {
                if (response.Response_Status == Model.Credit_Card_Processor.CardPointe.ResponseStatus.Approved)
                {
                    if (response.Retrieval_Reference != null)
                    {
                        if (response.processor?.Card_Connect != null)
                        {
                            await this.card_Connect.Void(null, response.Retrieval_Reference, response.processor.Card_Connect);
                        }
                    }
                }
            }
            return;
        }

        private void ACH_Web(Model.Iotp_Processor.Schema.Iotp iotp)
        {
            // Implement ACH Web processing logic here
        }
        /*
                        parent.TransactionType.TransState = "PASS"
                        For Each _split In ACHW.Splits.RevenueSplits.Revenue_Splits()
                            _split.structBankResp.ResultId = BankResponse.ResultId
                            If (_split.structTransaction.TransState = "FAIL") Then
                                parent.TransactionType.TransState = "FAIL"
                            End If
                        Next

         */
    }
}
