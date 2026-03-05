using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer.IotpProcessor
{
    public class Credit_Card
    {
        private readonly Revenue_Split revenue_Split;

        public Credit_Card(Revenue_Split revenue_Split) { 
            this.revenue_Split= revenue_Split;
        }

        public void Send(Model.Iotp_Processor.Schema.Iotp iotp) {
            var splits = this.revenue_Split.Split(iotp);

            foreach (var split in splits)
            {
                
            }

        }

    }
}
/*
        Public Shared Sub sendTransToBank(CreditCard As CreditCard, Production As Boolean)
            Dim _RevenueSplit As RevenueSplit
            Dim Merchants As New Merchants(Production)

            For Each _RevenueSplit In CreditCard.Splits.RevenueSplits.Revenue_Splits()
                _RevenueSplit.structTransaction = CreditCard.parent.IOTPTransaction.TransactionType
                If Not _RevenueSplit.Merchant.CardConnect Is Nothing Then
                    sendTransToBankCardConnect(CreditCard, _RevenueSplit, Production)
                ElseIf Not _RevenueSplit.Merchant.SnapPay Is Nothing And Not _RevenueSplit.ServiceFee Then
                    sendTransToBankSnapPay(CreditCard, _RevenueSplit, (
                        From fee In CreditCard.Splits.RevenueSplits.Revenue_Splits()
                        Where fee.ServiceFee
                        Select fee
                        ).FirstOrDefault(), Production)
                End If
            Next
        End Sub
 */