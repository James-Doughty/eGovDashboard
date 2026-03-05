using BusinessObjectLayer.ProcessPending;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Model.Iotp_Processor;
using Serilog.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BusinessObjectLayer.IotpProcessor
{
    public class Payment_Processor(Model.Parser.TransactionType transactionType, 
        BusinessObjectLayer.IotpProcessor.File file,
        ILogger<Payment_Processor> logger, BusinessObjectLayer.Security.IEncryption encryption, 
        IXmlToJson xmlToJson, BaselinePurchase baselinePurchase) : IPaymentProcessor
    {
        private readonly Model.Parser.TransactionType transactionType = transactionType;
        private readonly BusinessObjectLayer.IotpProcessor.File file = file;
        private readonly ILogger<Payment_Processor> logger = logger;
        private readonly BusinessObjectLayer.Security.IEncryption encryption = encryption;
        private readonly IXmlToJson xmlToJson = xmlToJson;
        private readonly BaselinePurchase baselinePurchase = baselinePurchase;

        public XDocument? Parse_XML(String data)
        {
            //Load XML into variable
            var xml = loadXMLTransaction(data);
            if (xml != null)
            {
                var json = xmlToJson.Convert(xml);
                Parse(json);
            }
            return xml;
        }

        public string? Parse_Json(String data)
        {
            var iotp = Newtonsoft.Json.JsonConvert.DeserializeObject<Model.Iotp_Processor.Schema.Iotp>(data);
            return Parse(iotp);
        }

        private string Parse(Model.Iotp_Processor.Schema.Iotp iotp) {
            switch (iotp.TransType)
            {
                case Model.Parser.TransactionTypeEnum.BaselinePurchase:
                    {
                        BaselinePurchase(iotp);
                        break;
                    }
            }
            return "";
        }

        private string BaselinePurchase(Model.Iotp_Processor.Schema.Iotp iotp)
        {
            file.checkDupTransaction_File(iotp.IOTPTransId);
            this.baselinePurchase.Purchase(iotp);
            return "";
        }


        /*
                        'Load payment information from XML
                        _payment = New Payment(Me)

                        File.checkDupTransaction_File(TransactionType.IOTPTrans_ID)

                        _payment.SendTrans()

                        If TransactionType.TransState = "FAIL" Then
                            createNormalResp("Failed", "Unspecified", _payment.BankResponse)
                        Else
                            createNormalResp("CompletedOk", "STO_SUCCESSFUL", _payment.BankResponse, TransactionType.TransactionType = "BaselineStore")
                        End If

                        If Not File.SaveTransactionInQueue(_payment) Then
                            Email.sendEMail(_payment.IOTPTransaction.TransactionType.IOTPTrans_ID, "IOTP Transaction Store Exception", _xmlTransaction.InnerXml)
                        End If
         */

        private XDocument loadXMLTransaction(string xmlTransactionStream)
        {
            try
            {
                var _xmlTransaction = XDocument.Parse(xmlTransactionStream);
                file.storeTransaction_FileIn(xmlTransactionStream);
                return _xmlTransaction;
            }
            catch(Exception ex)
            {
                if (xmlTransactionStream.Trim().Length > 0)
                {
                    logger.LogCritical("Bad XML file - " + Environment.MachineName, ex.StackTrace + encryption.Encrypt(xmlTransactionStream));
                }
                throw new IOTPException(ErrorCode.STO_XML_INVALID);
            }
        }
    }
}
/*
        ''' <summary>
        ''' Parse the IOTP
        ''' </summary>
        ''' <param name="xmlTransaction"></param>
        ''' <returns></returns>
        Public Function parseIOTP(ByVal xmlTransaction As String) As Xml.XmlDocument
            Try
                'Load XML into variable
                loadXMLTransaction(xmlTransaction)

                'Load XML Transaction Type
                TransactionType = New TransactionType(_xmlTransaction)

                'Determine Transaction Type
                Select Case TransactionType.TransactionType
                    Case "BaselinePurchase", "BaselineStore"

                        'Load payment information from XML
                        _payment = New Payment(Me)

                        File.checkDupTransaction_File(TransactionType.IOTPTrans_ID)

                        _payment.SendTrans()

                        If TransactionType.TransState = "FAIL" Then
                            createNormalResp("Failed", "Unspecified", _payment.BankResponse)
                        Else
                            createNormalResp("CompletedOk", "STO_SUCCESSFUL", _payment.BankResponse, TransactionType.TransactionType = "BaselineStore")
                        End If

                        If Not File.SaveTransactionInQueue(_payment) Then
                            Email.sendEMail(_payment.IOTPTransaction.TransactionType.IOTPTrans_ID, "IOTP Transaction Store Exception", _xmlTransaction.InnerXml)
                        End If

                    Case "BaselineDelete", "X-Test-Delete"
                        Dim BaselineUnstore As New BaselineUnstore(Me)
                        BaselineUnstore.SendTrans(True)
                        If TransactionType.TransState = "FAIL" Then
                            createNormalResp("Failed", "Unspecified", BaselineUnstore.Unstore.BankResponse)
                        Else
                            createNormalResp("CompletedOk", "STO_SUCCESSFUL", BaselineUnstore.Unstore.BankResponse)
                        End If

                    Case "QueryFimsDoc"
                        'Load payment information from XML
                        QueryFimsDoc.getFimsDDoc(Me)

                    Case "X-Test-QueryFimsDoc"
                        'Load payment information from XML
                        QueryFimsDoc.getFimsTestDDoc(Me)

                    Case "BaselineInquiry", "X-Test-Inquiry"
                        'Load payment information from XML
                        BaselineInquiry.inquire(Me, True)

                    Case "BaselineVoid"
                        Dim BaselineVoid As New BaselineVoid(Me)

                        If TransactionType.TransState = "FAIL" Then
                            createNormalResp("Failed", "Unspecified", BaselineVoid.Void.BankResponse)
                        Else
                            createNormalResp("CompletedOk", "STO_SUCCESSFUL", BaselineVoid.Void.BankResponse)
                        End If

                    Case "X-Test-VoidOk"
                        Dim Void As New Void(Me)
                        Dim Bank As New Bank

                        Void.BankResponse = New BankResponse
                        Void.BankResponse.Status = "approved"

                        Bank.parseBankResp(Void.BankResponse, Void.IOTPTransaction)

                        createNormalResp("CompletedOk", "STO_SUCCESSFUL", Void.BankResponse)
                    Case "X-Test-Failed-Void"
                        Dim Void As New Void(Me)
                        Dim Bank As New Bank

                        Void.BankResponse = New BankResponse
                        Void.BankResponse.Status = "accepted"

                        Bank.parseBankResp(Void.BankResponse, Void.IOTPTransaction)

                        createNormalResp("Failed", "STO_SUCCESSFUL", Void.BankResponse)
                        '
                    Case "BaselineVoidNoBank"
                        Dim BaselineVoid As New BaselineVoid(Me)

                        createNormalResp("CompletedOk", "STO_SUCCESSFUL", BaselineVoid.Void.BankResponse)

                    Case "BaselineRefund"
                        Dim BaselineRefund As New BaselineRefund(Me)
                        If TransactionType.TransState = "FAIL" Then
                            createNormalResp("Failed", "Unspecified", BaselineRefund.Refund.BankResponse)
                        Else
                            createNormalResp("CompletedOk", "STO_SUCCESSFUL", BaselineRefund.Refund.BankResponse)
                        End If

                    Case "BaselineRefundNoBank"
                        Dim BaselineRefund As New BaselineRefund(Me)
                        If TransactionType.TransState = "FAIL" Then
                            createNormalResp("Failed", "Unspecified", BaselineRefund.Refund.BankResponse)
                        Else
                            createNormalResp("CompletedOk", "STO_SUCCESSFUL", BaselineRefund.Refund.BankResponse)
                        End If

                    Case "X-Test-RefundOk"
                        Dim Refund As New Refund(Me)
                        Dim Bank As New Bank

                        Refund.BankResponse = New BankResponse
                        Refund.BankResponse.Status = "approved"

                        Bank.parseBankResp(Refund.BankResponse, Refund.IOTPTransaction)

                        createNormalResp("CompletedOk", "STO_SUCCESSFUL", Refund.BankResponse)
                    Case "X-Test-Failed-Refund"
                        Dim Refund As New Refund(Me)
                        Dim Bank As New Bank

                        Refund.BankResponse = New BankResponse
                        Refund.BankResponse.Status = "accepted"

                        Bank.parseBankResp(Refund.BankResponse, Refund.IOTPTransaction)

                        createNormalResp("Failed", "STO_SUCCESSFUL", Refund.BankResponse)

                    Case "BaselinePullOff"
                        Dim BaselinePulloff As New BaselinePullOff(Me)
                        createNormalResp("CompletedOk", "STO_SUCCESSFUL", BaselinePulloff.Refund.BankResponse)

                    Case "BaselineReturn"
                        Dim BaselineReturn As New BaselineReturn(Me)

                        createNormalResp("CompletedOk", "STO_SUCCESSFUL", BaselineReturn.Return.BankResponse)

                    Case "BaselineReturnVoid"
                        Dim BaselineReturnVoid As New BaselineReturnVoid(Me)

                        If TransactionType.TransState = "FAIL" Then
                            createNormalResp("Failed", "Unspecified", BaselineReturnVoid.Return.BankResponse)
                        Else
                            createNormalResp("CompletedOk", "STO_SUCCESSFUL", BaselineReturnVoid.Return.BankResponse)
                        End If

                    Case "BaselineVoidCancel"
                        Dim BaselineVoidCancel As New BaselineVoidCancel(Me)

                        createNormalResp("CompletedOk", "STO_SUCCESSFUL", BaselineVoidCancel.Void.BankResponse)

                    Case "BaselineRefundCancel"
                        Dim BaselineRefundCancel As New BaselineRefundCancel(Me)

                        createNormalResp("CompletedOk", "STO_SUCCESSFUL", BaselineRefundCancel.Void.BankResponse)

                    Case "QueryMIDTID"
                        MIDTID.MIDTID(Me)

                    Case "X-Test-CompletedOk", "X-Test-StoreOk", "X-Test-BaselineStore"
                        Dim Bank As New Bank()
                        Dim BankResponse As New BankResponse

                        _payment = New Payment(Me)

                        _payment.SendTrans()

                        If TransactionType.TransState = "FAIL" Then
                            createNormalResp("Failed", "Unspecified", _payment.BankResponse)
                        Else
                            createNormalResp("CompletedOk", "STO_SUCCESSFUL", _payment.BankResponse, , TransactionType.TransactionType = "BaselineStore")
                        End If

                        'createNormalResp("CompletedOk", "STO_SUCCESSFUL", BankResponse,, TransactionType.TransactionType = "BaselineStore")

                    Case "X-Test-UnstoreOk"
                        Dim BaselineUnstore As New BaselineUnstore(Me)
                        Dim Bank As New Bank()
                        BaselineUnstore.Unstore.BankResponse = New BankResponse
                        BaselineUnstore.Unstore.BankResponse.Status = "accepted"
                        Bank.parseBankResp(BaselineUnstore.Unstore.BankResponse, BaselineUnstore.Unstore.IOTPTransaction)

                        createNormalResp("Failed", "STO_SUCCESSFUL", BaselineUnstore.Unstore.BankResponse)

                    Case "X-Test-DeleteFailed"
                        Dim BaselineUnstore As New BaselineUnstore(Me)
                        Dim Bank As New Bank()
                        BaselineUnstore.Unstore.BankResponse = New BankResponse
                        BaselineUnstore.Unstore.BankResponse.Status = "decline"
                        Bank.parseBankResp(BaselineUnstore.Unstore.BankResponse, BaselineUnstore.Unstore.IOTPTransaction)

                        createNormalResp("Failed", "STO_SUCCESSFUL", BaselineUnstore.Unstore.BankResponse)

                    Case "X-Test-Failed"
                        Dim Bank As New Bank()
                        Dim BankResponse As New BankResponse

                        _payment = New Payment(Me)

                        BankResponse.Status = "decline"
                        Bank.parseBankResp(BankResponse, _payment.IOTPTransaction)

                        createNormalResp("Failed", "STO_SUCCESSFUL", BankResponse)

                    Case "X-Test-Failed-BillingId"
                        Dim Bank As New Bank()
                        Dim BankResponse As New BankResponse

                        _payment = New Payment(Me)

                        BankResponse.Status = "nosuchbillingid"
                        Bank.parseBankResp(BankResponse, _payment.IOTPTransaction)

                        createNormalResp("Failed", "BANK_INVALID_BILLINGID", BankResponse)
                    Case "X-Test-Failed-BrandNotSupp"
                        Dim Bank As New Bank()
                        Dim BankResponse As New BankResponse

                        _payment = New Payment(Me)
                        BankResponse.Status = "BrandNotSupp"
                        Bank.parseBankResp(BankResponse, _payment.IOTPTransaction)
                        createNormalResp("Failed", "BrandNotSupp", BankResponse)

                    Case "X-Test-Failed-CurrNotSupp"
                        Dim Bank As New Bank()
                        Dim BankResponse As New BankResponse

                        _payment = New Payment(Me)
                        BankResponse.Status = "CurrNotSupp"
                        Bank.parseBankResp(BankResponse, _payment.IOTPTransaction)
                        createNormalResp("Failed", "CurrNotSupp", BankResponse)

                    Case "X-Test-Failed-AuthError"
                        Dim Bank As New Bank()
                        Dim BankResponse As New BankResponse

                        _payment = New Payment(Me)
                        BankResponse.Status = "AuthError"
                        Bank.parseBankResp(BankResponse, _payment.IOTPTransaction)
                        createNormalResp("Failed", "AuthError", BankResponse)

                        'Load payment information from XML
                        _payment = New Payment(Me)
                    Case "X-Test-Failed-InsuffFunds"
                        Dim Bank As New Bank()
                        Dim BankResponse As New BankResponse

                        _payment = New Payment(Me)
                        BankResponse.Status = "InsuffFunds"
                        Bank.parseBankResp(BankResponse, _payment.IOTPTransaction)
                        createNormalResp("Failed", "InsuffFunds", BankResponse)

                        'Load payment information from XML
                        _payment = New Payment(Me)
                        'Load payment information from XML
                        _payment = New Payment(Me)

                    Case "X-Test-Failed-InstBrandInvalid"
                        Dim Bank As New Bank()
                        Dim BankResponse As New BankResponse

                        _payment = New Payment(Me)
                        BankResponse.Status = "InstBrandInvalid"
                        Bank.parseBankResp(BankResponse, _payment.IOTPTransaction)
                        createNormalResp("Failed", "InstBrandInvalid", BankResponse)

                        'Load payment information from XML
                        _payment = New Payment(Me)
                        'Load payment information from XML
                        _payment = New Payment(Me)

                    Case "X-Test-Failed-InstNotValid"
                        Dim Bank As New Bank()
                        Dim BankResponse As New BankResponse

                        _payment = New Payment(Me)
                        BankResponse.Status = "InstNotValid"
                        Bank.parseBankResp(BankResponse, _payment.IOTPTransaction)
                        createNormalResp("Failed", "InstNotValid", BankResponse)

                    Case "X-Test-Failed-BadInstrument"
                        Dim Bank As New Bank()
                        Dim BankResponse As New BankResponse

                        _payment = New Payment(Me)
                        BankResponse.Status = "BadInstrument"
                        Bank.parseBankResp(BankResponse, _payment.IOTPTransaction)
                        createNormalResp("Failed", "BadInstrument", BankResponse)

                    Case "X-Test-Failed-Unspecified"
                        Dim Bank As New Bank()
                        Dim BankResponse As New BankResponse

                        _payment = New Payment(Me)
                        BankResponse.Status = "Unspecified"
                        Bank.parseBankResp(BankResponse, _payment.IOTPTransaction)
                        createNormalResp("Failed", "Unspecified", BankResponse)

                    Case Else
                        Throw New IOTPException(ErrorCode.STO_UNKNOWN_TRANS_TYPE)
                End Select
            Catch exIOTP As IOTPException
                If (exIOTP.getErrorCode() <> ErrorCode.STO_FIMS_BAD_PROCESS_REF) Then
                    Email.sendEMail("", "IOTPException", exIOTP.getMessage())
                End If

                File.storeTransaction_FileIn(xmlTransaction)
                Console.WriteLine(exIOTP.getMessage())
                'Save the in file on errors
                Dim strRespBlkName As String = Nothing
                Select Case TransactionType.TransactionType
                    Case "BaselineVoid", "BaselineVoidNoBank"
                        strRespBlkName = "VoidRespBlk"
                    Case "BaselineRefund", "BaselineRefundNoBank", "BaselineReturn"
                        strRespBlkName = "RefundRespBlk"
                    Case "BaselineReturn", "BaselineReturnVoid"
                        strRespBlkName = "ReturnRespBlk"
                    Case "BaselineUnstore"
                        strRespBlkName = "BaselineUnstore"
                    Case Else
                        strRespBlkName = "PayRespBlk"
                End Select

                If exIOTP.getErrorCode = ErrorCode.STO_DB_FAIL_ACCEPTED Then
                    'storeTransactionOnDBFail()
                    Dim _structBankResp As New BankResponse
                    _structBankResp.ResultId = exIOTP.getMessage()
                    createNormalResp("CompletedOk", "STO_ACCEPTED", _structBankResp)
                Else
                    xmlTransResponse = exIOTP.setXMLErrorResponse(strRespBlkName, _xmlTransaction)
                    If xmlTransaction.Trim.Length > 0 And exIOTP.getErrorCode() <> ErrorCode.STO_FIMS_BAD_PROCESS_REF Then
                        Email.sendEMail(TransactionType.IOTPTrans_ID, "IOTP Transaction Exception", exIOTP.getMessage() & vbCrLf & exIOTP.StackTrace)
                    End If
                End If
            Catch ex As Exception
                Email.sendEMail("", "Exception", ex.StackTrace)
                Console.WriteLine(ex.StackTrace)
                'Hopefully program will never hit this block.
                Dim strRespBlkName As String = Nothing
                Dim exUnknownIOTP As IOTPException = New IOTPException(ErrorCode.STO_UNKNOWN_EXCEPTION)

                'Save the in file on errors
                File.storeTransaction_FileIn(xmlTransaction)

                If _xmlTransaction.SelectSingleNode("/IotpMessage/VoidRespBlk") IsNot Nothing Then
                    strRespBlkName = "VoidRespBlk"
                ElseIf _xmlTransaction.SelectSingleNode("/IotpMessage/RefundRespBlk") IsNot Nothing Then
                    strRespBlkName = "RefundRespBlk"
                Else
                    strRespBlkName = "PayRespBlk"
                End If

                xmlTransResponse = exUnknownIOTP.setXMLErrorResponse(strRespBlkName, _xmlTransaction)

                'Log error
                EventLog.WriteEntry("IOTP Service", ex.Message)
                Email.sendEMail(TransactionType.IOTPTrans_ID, "IOTP Service Exception", ex.Message & vbCrLf & ex.StackTrace)
            Finally
                _xmlTransaction.SelectSingleNode("/IotpMessage").AppendChild(xmlTransResponse)
                ValidateBrand(_xmlTransaction)
                Security.maskSensitiveInfo(_xmlTransaction)
            End Try

            File.storeTransaction_FileOut(_xmlTransaction.OuterXml)

            Return _xmlTransaction
        End Function
 */