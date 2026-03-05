//using BusinessObjectLayer.IotpProcessor;
//using Microsoft.Data.SqlClient;
//using Microsoft.Extensions.Options;
//using Model.ProcessPending.Schema;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Xml.Linq;

//namespace BusinessObjectLayer.ProcessPending
//{
//    public class ProcessPending
//    {
//        private readonly DataAccessLayer.IIotp_Transaction_Detail_Card iotp_Transaction_Detail_Card;
//        private readonly DataAccessLayer.IIotp_Customer iotp_Customer;
//        private readonly DataAccessLayer.IIotp_Transaction iotp_Transaction;
//        private readonly DataAccessLayer.IIotp_Brand iotp_Brand;
//        private readonly DataAccessLayer.IIotp_Result iotp_Result;
//        private readonly DataAccessLayer.IIotp_Transaction_Status iotp_Transaction_Status;
//        private readonly DataAccessLayer.IIotp_Transaction_Type iotp_Transaction_Type;
//        private readonly DataAccessLayer.IConfiguration configuration;
//        private readonly IOptions<Model.ConnectionStrings> __databaseConfiguration;

//        public ProcessPending(DataAccessLayer.IIotp_Customer iotp_Customer,
//            DataAccessLayer.IIotp_Transaction_Detail_Card iotp_Transaction_Detail_Card,
//            DataAccessLayer.IIotp_Transaction iotp_Transaction,
//            DataAccessLayer.IIotp_Result iotp_Result,
//            DataAccessLayer.IIotp_Transaction_Status iotp_Transaction_Status,
//            DataAccessLayer.IIotp_Transaction_Type iotp_Transaction_Type,
//            DataAccessLayer.IConfiguration configuration,
//            IOptions<Model.ConnectionStrings> __databaseConfiguration,
//            DataAccessLayer.IIotp_Brand iotp_Brand)
//        {
//            this.iotp_Customer = iotp_Customer;
//            this.iotp_Brand = iotp_Brand;
//            this.iotp_Result = iotp_Result;
//            this.iotp_Transaction_Status = iotp_Transaction_Status;
//            this.iotp_Transaction_Type = iotp_Transaction_Type;
//            this.configuration = configuration;
//            this.iotp_Transaction = iotp_Transaction;
//            this.__databaseConfiguration = __databaseConfiguration;
//            this.iotp_Transaction_Detail_Card = iotp_Transaction_Detail_Card;
//        }


//        public async Task<bool> Save_Transaction(Iotp iotp, DateTime fileDate)
//        {
//            var connection = new SqlConnection(this.__databaseConfiguration.Value.SQLServer);
//            var transaction = connection.BeginTransaction();
//            try
//            {
//                var service_account = await this.configuration.Service_Account();
//                var customer = await Save_Iotp_Customer(iotp, int.Parse(service_account.Value), transaction);
//                var iotp_transaction = await Save_Iotp_Transaction(iotp, customer.Id, int.Parse(service_account.Value), fileDate, transaction);
//                transaction.Commit();
//                return true;
//            }
//            catch (Exception)
//            {
//                transaction.Rollback();
//                return false;
//            }
//        }

//        private async Task<Model.Iotp_Customer?> Save_Iotp_Customer(Iotp iotp,
//            int? user_Id_Stamp,
//            SqlTransaction _sqlTransaction)
//        {
//            Model.Iotp_Customer customer = new()
//            {
//                Address_1 = iotp?.BillTo?.Postal.Street.Line1,
//                Address_2 = iotp?.BillTo?.Postal.Street.Line2,
//                Address_3 = iotp?.BillTo?.Postal.Street.Line3,
//                City = iotp?.BillTo?.Postal.City,
//                Company = iotp?.BillTo?.Postal.Company,
//                Country = iotp?.BillTo?.Postal.CountryCode,
//                Email = iotp?.BillTo?.Email,
//                First_Name = iotp?.BillTo?.Postal.Name.First,
//                Last_Name = iotp?.BillTo?.Postal.Name.Last,
//                Middle_Name = iotp?.BillTo?.Postal.Name.Middle,
//                Phone = iotp?.BillTo?.Phone,
//                Prefix = iotp?.BillTo?.Postal.Name.Prefix,
//                Suffix = iotp?.BillTo?.Postal.Name.Suffix,
//                State = iotp?.BillTo?.Postal.StateProv,
//                Zip = iotp?.BillTo?.Postal.PostalCode,
//                User_Id_Stamp = user_Id_Stamp
//            };

//            if (iotp?.Payment?.Terminal?.Profile?.Id != null)
//            {
//                customer = await iotp_Customer.By_Profile_Id_Account_Id(iotp?.Payment?.Terminal?.Profile?.Id, iotp?.Payment?.Terminal?.Profile?.AccountId);
//            }

//            customer = await iotp_Customer.Save(customer, _sqlTransaction);

//            return customer;
//        }

//        private async Task<Model.Iotp_Transaction?> Save_Iotp_Transaction(Iotp iotp,
//            int? customerId,
//            int? user_Id_Stamp,
//            DateTime fileDate,
//            SqlTransaction _sqlTransaction)
//        {
//            Model.Iotp_Transaction iotp_Transaction = new()
//            {
//                Amount = iotp?.Amount,
//                Capture_Date = fileDate,
//                Currency = iotp?.Currency,
//                Iotptrans_Id = iotp?.IOTPTransId,
//                Iotp_Brand_Id = await Iotp_Brand_Id(iotp?.Brand),
//                Iotp_Customer_Id = customerId,
//                Iotp_Result_Id = await Iotp_Result_Id(iotp?.Brand),
//                Iotp_Transaction_Status_Id = await Iotp_Transaction_Status_Id(iotp.Banks.Iotp_Transaction_Status),
//                Iotp_Transaction_Type_Id = await Iotp_Transaction_Type_Id(iotp.IOTPTransType),
//                Refund_Date = null,
//                Iotp_Transaction_Id = null,
//                Settle_Date = null,
//                Time_Stamp = DateTime.Now,
//                Update_Userid = "iotp",
//                User_Id_Stamp = user_Id_Stamp,
//                Void_Date = null,
//            };

//            iotp_Transaction = await this.iotp_Transaction.Save(iotp_Transaction, _sqlTransaction);

//            return iotp_Transaction;
//        }

//        private async Task Save_Card(Iotp iotp,
//            int? user_Id_Stamp,
//            SqlTransaction _sqlTransaction) {

//            foreach (var bank in iotp.Banks.Bank) {
//                if (iotp?.Payment?.Card != null)
//                {
//                    Model.Iotp_Transaction_Detail_Card iotp_Transaction_Detail_Card = new() {
//                        Account_Type_Id = 0,
//                        Authorization_Code = bank.AuthCode,
//                        Card_Holder_Name = iotp?.Payment?.Card.Name,
//                        Expiration = iotp?.Payment?.Card?.ExpDate?.Date,
//                        Iotp_Transaction_Id = "",
//                        Number = "",
//                        Processor_Reference = "",
//                        Settlement_Date = "",
//                        Time_Stamp = "",
//                        Token = "",
//                        User_Id_Stamp = ""
//                    }
    
//                iotp_Transaction_Detail_Card = await this.iotp_Transaction_Detail_Card.Save(iotp_Transaction_Detail_Card, _sqlTransaction);
//                }
//            }
//        }
//        /*
//                            If payment.IOTPTransaction.TransactionType.Store Then
//                                sqlComm.CommandText = "SP_IOTP_INSERT_CARD"
//                                sqlComm.Parameters.AddWithNullableValue("@strTransactionID", strTransactionNum)

//                                sqlComm.Parameters.AddWithNullableValue("@strPnref", Nothing)
//                                sqlComm.Parameters.AddWithNullableValue("@strAuthcode", Nothing)
//                                sqlComm.Parameters.AddWithNullableValue("@strCard_Name", payment.CreditCard.Name)
//                                sqlComm.Parameters.AddWithNullableValue("@strCard_Number", payment.CreditCard.Number)
//                                sqlComm.Parameters.AddWithNullableValue("@strCard_Exp", payment.CreditCard.ExprDate)

//                                Dim Merchants As New Merchants(True)
//                                Dim Merchant = Merchants.Default()

//                                sqlComm.Parameters.AddWithNullableValue("@AccountType", Merchant.AccountType)
//                                sqlComm.Parameters.AddWithNullableValue("@strBillingId", payment.CreditCard.Profile & "/" & payment.CreditCard.AccountId & "/" & payment.CreditCard.DefaultAccount)
//                                sqlComm.Parameters.AddWithNullableValue("@token", payment.CreditCard.Token)

//                                Console.WriteLine("@strTransactionID" & strTransactionNum)
//                                Console.WriteLine("@strCard_Name" & payment.CreditCard.Name)
//                                Console.WriteLine("@strCard_Number" & payment.CreditCard.Number)
//                                Console.WriteLine("@strCard_Exp" & payment.CreditCard.ExprDate)

//                                If Not payment.IOTPTransaction.TransactionType.Store Then
//                                    sqlComm.Parameters.AddWithNullableValue("@dateUnstoreDate", Now)
//                                End If

//                                If _sqlConnPool.State = ConnectionState.Closed Then
//                                    _sqlConnPool.Open()
//                                End If

//                                sqlComm.ExecuteNonQuery()

//                                sqlComm.Parameters.Clear()
//                            Else
//                                For Each _bankresponse In payment.BankRespones.BankResponse
//                                    Console.WriteLine("EXEC SP_IOTP_INSERT_CARD")

//                                    sqlComm.CommandText = "SP_IOTP_INSERT_CARD"
//                                    sqlComm.Parameters.AddWithNullableValue("@strTransactionID", strTransactionNum)

//                                    sqlComm.Parameters.AddWithNullableValue("@strPnref", _bankresponse.TransId)
//                                    sqlComm.Parameters.AddWithNullableValue("@strAuthcode", _bankresponse.AuthCode)
//                                    sqlComm.Parameters.AddWithNullableValue("@strCard_Name", payment.CreditCard.Name)
//                                    sqlComm.Parameters.AddWithNullableValue("@strCard_Number", payment.CreditCard.Number)
//                                    sqlComm.Parameters.AddWithNullableValue("@strCard_Exp", payment.CreditCard.ExprDate)
//                                    sqlComm.Parameters.AddWithNullableValue("@AccountType", _bankresponse.AccountType)
//                                    sqlComm.Parameters.AddWithNullableValue("@strBillingId", payment.CreditCard.Profile)
//                                    sqlComm.Parameters.AddWithNullableValue("@token", payment.CreditCard.Token)

//                                    Console.WriteLine("@strTransactionID" & strTransactionNum)

//                                    Console.WriteLine("@strPnref" & _bankresponse.TransId)
//                                    Console.WriteLine("@strAuthcode" & _bankresponse.AuthCode)
//                                    Console.WriteLine("@strCard_Name" & payment.CreditCard.Name)
//                                    Console.WriteLine("@strCard_Number" & payment.CreditCard.Number)
//                                    Console.WriteLine("@strCard_Exp" & payment.CreditCard.ExprDate)
//                                    Console.WriteLine("@AccountType" & _bankresponse.AccountType)
//                                    Console.WriteLine("@strBillingId" & _bankresponse.Token)

//                                    If Not payment.IOTPTransaction.TransactionType.Store Then
//                                        sqlComm.Parameters.AddWithNullableValue("@dateUnstoreDate", Now)
//                                    End If

//                                    If _sqlConnPool.State = ConnectionState.Closed Then
//                                        _sqlConnPool.Open()
//                                    End If

//                                    sqlComm.ExecuteNonQuery()

//                                    sqlComm.Parameters.Clear()
//                                Next
//                            End If
//         */

//        private async Task<int?> Iotp_Brand_Id(string? brand)
//        {
//            var iotp_brand = await this.iotp_Brand.By_BrandId(brand);
//            if (iotp_brand != null)
//            {
//                return iotp_brand.Id;
//            }
//            return null;
//        }

//        private async Task<int?> Iotp_Result_Id(string? result)
//        {
//            var iotp_result = await this.iotp_Result.By_Result(result);
//            if (iotp_result != null)
//            {
//                return iotp_result.Id;
//            }
//            return null;
//        }

//        private async Task<int?> Iotp_Transaction_Status_Id(string? result)
//        {
//            var iotp_Transaction_Status = await this.iotp_Transaction_Status.By_Transaction_State(result);
//            if (iotp_Transaction_Status != null)
//            {
//                return iotp_Transaction_Status.Id;
//            }
//            return null;
//        }

//        private async Task<int?> Iotp_Transaction_Type_Id(string? result)
//        {
//            var iotp_Transaction_Type = await this.iotp_Transaction_Type.By_Transaction_Type(result);
//            if (iotp_Transaction_Type != null)
//            {
//                return iotp_Transaction_Type.Id;
//            }
//            return null;
//        }
//    }
//}