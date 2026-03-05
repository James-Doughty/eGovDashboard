using Model.Iotp_Processor;
using Model.ProcessPending.Schema;
using System.Xml.Linq;
using System.Xml.XPath;

namespace BusinessObjectLayer.ProcessPending
{
    public class XmlToJson : IXmlToJson
    {
        private readonly Security.ITokenGenerator _tokenGenerator;
        public XmlToJson(Security.ITokenGenerator _tokenGenerator) {
            this._tokenGenerator = _tokenGenerator;
        }

        public Model.ProcessPending.Schema.Iotp Convert(XDocument data)
        {
            Model.ProcessPending.Schema.Iotp iotp = new();

            iotp.IOTPTransId = IOTPTransId(data);
            iotp.IOTPTransType = IOTPTransType(data);
            iotp.Brand = Brand(data);
            iotp.Amount = Amount(data);
            iotp.Currency = Currency(data);
            iotp.BillTo = BillTo(data);
            iotp.Payment = Payment(data, iotp.Brand);
            iotp.Revenue = Revenue(data);
            iotp.Status = Status(data);
            iotp.Banks = Banks(data);

            return iotp;
        }

        private static string IOTPTransId(XDocument data)
        {
            var TransIdNode = data.XPathSelectElement("/IotpMessage/TransRefBlk/TransId");

            if (TransIdNode == null)
            {
                throw new IOTPException(ErrorCode.STO_TRANS_NODE_NOT_FOUND);
            }

            var IOTPTransIdAttribute = TransIdNode.Attribute("IOTPTransId");

            if (IOTPTransIdAttribute == null)
            {
                throw new IOTPException(ErrorCode.STO_TRANS_ID_NOT_FOUND);
            }
            return IOTPTransIdAttribute.Value;
        }

        private static string IOTPTransType(XDocument data)
        {
            var TransIdNode = data.XPathSelectElement("/IotpMessage/TransRefBlk/TransId");

            if (TransIdNode == null)
            {
                throw new IOTPException(ErrorCode.STO_TRANS_NODE_NOT_FOUND);
            }

            var IOTPTransTypeAttribute = TransIdNode.Attribute("IOTPTransType");

            if (IOTPTransTypeAttribute == null)
            {
                throw new IOTPException(ErrorCode.STO_TRANS_ID_NOT_FOUND);
            }
            return IOTPTransTypeAttribute.Value;
        }

        private static string Brand(XDocument data)
        {
            var BrandSelectionNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/BrandSelection");

            if (BrandSelectionNode == null)
            {
                throw new IOTPException(ErrorCode.STO_BRAND_SEL_NOT_FOUND);
            }
            else
            {
                var BrandRefNode = BrandSelectionNode.Attribute("BrandRef");
                if (BrandRefNode == null)
                {
                    throw new IOTPException(ErrorCode.STO_PAY_BRAND_NOT_FOUND);
                }

                var BrandListNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/BrandList/Brand[@ID='"  + BrandRefNode.Value + "']");
                if (BrandListNode == null)
                {
                    throw new IOTPException(ErrorCode.STO_PAY_BRAND_NOT_FOUND);
                }

                var BrandNode = BrandListNode.Attribute("BrandId");
                if (BrandNode == null)
                {
                    throw new IOTPException(ErrorCode.STO_PAY_BRAND_NOT_FOUND);
                }

                return BrandNode.Value;
            }
        }

        private static decimal Amount(XDocument data)
        {
            var CurrencyAmountNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/BrandList/CurrencyAmount");
            if (CurrencyAmountNode == null)
            {
                throw new IOTPException(ErrorCode.STO_CURR_AMOUNT_NOT_FOUND);
            }
            else
            {
                var AmountAttribute = CurrencyAmountNode.Attribute("Amount");
                if (AmountAttribute == null)
                {
                    throw new IOTPException(ErrorCode.STO_CURR_AMOUNT_NOT_FOUND);
                }
                else
                {
                    return decimal.Parse(AmountAttribute.Value);
                }
            }
        }

        private static string? Currency(XDocument data)
        {
            var CurrencyAmountNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/BrandList/CurrencyAmount");
            if (CurrencyAmountNode == null)
            {
                throw new IOTPException(ErrorCode.STO_CURR_AMOUNT_NOT_FOUND);
            }
            else
            {
                var CurrencyAttribute = CurrencyAmountNode.Attribute("CurrCode");
                return CurrencyAttribute?.Value;
            }
        }

        private static Model.ProcessPending.Schema.BillTo? BillTo(XDocument data)
        {
            var BillToNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/PaySchemeData/PackagedContent/*[local-name()='ECML']/BillTo");

            if (BillToNode == null)
            {
                return null;
            }
            else
            {
                Model.ProcessPending.Schema.BillTo billTo = new();

                var PostalNode = BillToNode.XPathSelectElement("Postal");
                if (PostalNode != null)
                {
                    var CountryCode = PostalNode.Attribute("CountryCode");
                    if (CountryCode != null)
                    {
                        billTo.Postal.CountryCode = System.Web.HttpUtility.UrlDecode(CountryCode.Value);
                    }

                    var PostalCode = PostalNode.Attribute("PostalCode");
                    if (PostalCode != null)
                    {
                        billTo.Postal.PostalCode = System.Web.HttpUtility.UrlDecode(PostalCode.Value);
                    }
                }

                var CompanyNode = BillToNode.XPathSelectElement("Postal/Company");
                if (CompanyNode != null)
                {
                    var Name = CompanyNode.Attribute("Name");
                    if (Name != null)
                    {
                        billTo.Postal.Company = System.Web.HttpUtility.UrlDecode(Name.Value);
                    }
                }

                var NameNode = BillToNode.XPathSelectElement("Postal/Name");
                if (NameNode != null)
                {
                    var Prefix = NameNode.Attribute("Prefix");
                    if (Prefix != null)
                    {
                        billTo.Postal.Name.Prefix = System.Web.HttpUtility.UrlDecode(Prefix.Value);
                    }
                    var First = NameNode.Attribute("First");
                    if (First != null)
                    {
                        billTo.Postal.Name.First = System.Web.HttpUtility.UrlDecode(First.Value);
                    }
                    var Middle = NameNode.Attribute("Middle");
                    if (Middle != null)
                    {
                        billTo.Postal.Name.Middle = System.Web.HttpUtility.UrlDecode(Middle.Value);
                    }
                    var Last = NameNode.Attribute("Last");
                    if (Last != null)
                    {
                        billTo.Postal.Name.Last = System.Web.HttpUtility.UrlDecode(Last.Value);
                    }
                    var Suffix = NameNode.Attribute("Suffix");
                    if (Suffix != null)
                    {
                        billTo.Postal.Name.Suffix = System.Web.HttpUtility.UrlDecode(Suffix.Value);
                    }
                }

                var StreetNode = BillToNode.XPathSelectElement("Postal/Street");
                if (StreetNode != null)
                {
                    var Line1 = StreetNode.Attribute("Line1");
                    if (Line1 != null)
                    {
                        billTo.Postal.Street.Line1 = System.Web.HttpUtility.UrlDecode(Line1.Value);
                    }
                    var Line2 = StreetNode.Attribute("Line2");
                    if (Line2 != null)
                    {
                        billTo.Postal.Street.Line2 = System.Web.HttpUtility.UrlDecode(Line2.Value);
                    }
                    var Line3 = StreetNode.Attribute("Line3");
                    if (Line3 != null)
                    {
                        billTo.Postal.Street.Line3 = System.Web.HttpUtility.UrlDecode(Line3.Value);
                    }
                }

                var CityNode = BillToNode.XPathSelectElement("Postal/City");
                if (CityNode != null)
                {
                    var Name = CityNode.Attribute("Name");
                    if (Name != null)
                    {
                        billTo.Postal.City = System.Web.HttpUtility.UrlDecode(Name.Value);
                    }
                }

                var StateProvNode = BillToNode.XPathSelectElement("Postal/StateProv");
                if (StateProvNode != null)
                {
                    var Name = StateProvNode.Attribute("Name");
                    if (Name != null)
                    {
                        billTo.Postal.StateProv = System.Web.HttpUtility.UrlDecode(Name.Value);
                    }
                }

                var EmailNode = BillToNode.XPathSelectElement("Online/Email");
                if (EmailNode != null)
                {
                    var Address = EmailNode.Attribute("Address");
                    if (Address != null)
                    {
                        billTo.Email = System.Web.HttpUtility.UrlDecode(Address.Value);
                    }
                }

                var PhoneNode = BillToNode.XPathSelectElement("Telecom/Phone");
                if (PhoneNode != null)
                {
                    var Number = PhoneNode.Attribute("Number");
                    if (Number != null)
                    {
                        billTo.Phone = System.Web.HttpUtility.UrlDecode(Number.Value);
                    }
                }
                return billTo;
            }
        }

        private static Model.ProcessPending.Schema.Payment Payment(XDocument data, string? brand)
        {
            var PaymentNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/PaySchemeData/PackagedContent/*[local-name()='ECML']/Payment");

            if (PaymentNode == null)
            {
                throw new IOTPException(ErrorCode.STO_CC_MISS_NODE);
            }
            else
            {
                Model.ProcessPending.Schema.Payment payment = new();

                if (brand == "ACHW")
                {
                    payment.Ach_Web = Ach_Web(data);
                }
                else if (brand == "ACHP")
                {
                    payment.Ach_PPD = Ach_PPD(data);
                }
                else {
                    payment.Card = Card(data);
                    payment.Terminal = Terminal(data);
                }

                return payment;
            }
        }

        private static Model.ProcessPending.Schema.Terminal? Terminal(XDocument data)
        {
            var CardNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/PaySchemeData/PackagedContent/*[local-name()='ECML']/Payment/Card");

            if (CardNode == null)
            {
                throw new IOTPException(ErrorCode.STO_CC_MISS_NODE);
            }
            else
            {
                if (CardNode?.Attribute("Terminal_Id") == null)
                {
                    return null;
                }
                Model.ProcessPending.Schema.Terminal terminal = new();
                if (CardNode?.Attribute("Number") != null)
                {
                    terminal.Number = System.Web.HttpUtility.UrlDecode(CardNode!.Attribute("Number")!.Value).Replace("-", "").Replace(" ", "");
                }
                if (CardNode?.Attribute("Name") != null)
                {
                    terminal.Name = System.Web.HttpUtility.UrlDecode(CardNode!.Attribute("Name")!.Value);
                }
                if (CardNode?.Attribute("Terminal_Id") != null)
                {
                    terminal.Terminal_Id = System.Web.HttpUtility.UrlDecode(CardNode!.Attribute("Terminal_Id")!.Value);
                }
                if (CardNode?.Attribute("Token") != null)
                {
                    terminal.Token = System.Web.HttpUtility.UrlDecode(CardNode!.Attribute("Token")!.Value);
                }
                if (CardNode?.Attribute("ExpDate") != null)
                {
                    var ExpDate = data.XPathSelectElement("/IotpMessage/PayReqBlk/PaySchemeData/PackagedContent/*[local-name()='ECML']/Payment/Card/ExpDate");

                    if (ExpDate != null)
                    {
                        terminal.ExpDate = new Model.ProcessPending.Schema.ExpDate();
                        if (ExpDate?.Attribute("Month") != null)
                        {
                            terminal.ExpDate.Month = int.Parse(ExpDate.Attribute("Month")!.Value);
                        }
                        if (ExpDate?.Attribute("Month") != null)
                        {
                            terminal.ExpDate.Year = int.Parse(ExpDate.Attribute("Year")!.Value);
                        }
                    }
                }
                return terminal;
            }
        }

        private static Model.ProcessPending.Schema.Card? Card(XDocument data)
        {
            var CardNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/PaySchemeData/PackagedContent/*[local-name()='ECML']/Payment/Card");

            if (CardNode == null)
            {
                throw new IOTPException(ErrorCode.STO_CC_MISS_NODE);
            }
            else
            {
                if (CardNode?.Attribute("Terminal_Id") != null)
                {
                    return null;
                }

                Model.ProcessPending.Schema.Card card = new();
                if (CardNode?.Attribute("Profile") != null)
                {
                    card.Profile = new();
                    card.Profile.Id = CardNode?.Attribute("Profile")?.Value;

                    if (CardNode?.Attribute("AccountId") != null)
                    {
                        int accountId;
                        if (int.TryParse(CardNode?.Attribute("AccountId")?.Value, out accountId))
                        {
                            card.Profile.Account_Id = accountId;
                        }                        
                    }

                    if (CardNode?.Attribute("DefaultAccount") != null)
                    {
                        card.Profile.DefaultAccount = CardNode?.Attribute("DefaultAccount")?.Value;
                    }
                }
                if (CardNode?.Attribute("Number") != null)
                {
                    card.Number = System.Web.HttpUtility.UrlDecode(CardNode!.Attribute("Number")!.Value).Replace("-", "").Replace(" ", "");
                }
                if (CardNode?.Attribute("Name") != null)
                {
                    card.Name = System.Web.HttpUtility.UrlDecode(CardNode!.Attribute("Name")!.Value);
                }
                if (CardNode?.Attribute("Token") != null)
                {
                    card.Token = System.Web.HttpUtility.UrlDecode(CardNode!.Attribute("Token")!.Value);
                }
                var ExpDate = data.XPathSelectElement("/IotpMessage/PayReqBlk/PaySchemeData/PackagedContent/*[local-name()='ECML']/Payment/Card/ExpDate");

                if (ExpDate != null)
                {
                    card.ExpDate = new Model.ProcessPending.Schema.ExpDate();
                    if (ExpDate?.Attribute("Month") != null)
                    {
                        card.ExpDate.Month = int.Parse(ExpDate.Attribute("Month")!.Value);
                    }
                    if (ExpDate?.Attribute("Month") != null)
                    {
                        card.ExpDate.Year = int.Parse(ExpDate.Attribute("Year")!.Value);
                    }
                }
                return card;
            }
        }

        private static Model.ProcessPending.Schema.Ach_Web? Ach_Web(XDocument data)
        {
            var AchNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/PaySchemeData/PackagedContent/*[local-name()='ECML']/Payment/ACH");

            if (AchNode == null)
            {
                throw new IOTPException(ErrorCode.STO_CC_MISS_NODE);
            }
            else
            {
                Model.ProcessPending.Schema.Ach_Web ach_Web = new();

                if (AchNode?.Attribute("Name") != null)
                {
                    ach_Web.Name = System.Web.HttpUtility.UrlDecode(AchNode!.Attribute("Name")?.Value);
                }

                if (AchNode?.Attribute("Name") != null)
                {
                    ach_Web.Header = System.Web.HttpUtility.UrlDecode(AchNode!.Attribute("Header")?.Value);
                }

                if (AchNode?.Attribute("Routing") != null)
                {
                    ach_Web.Routing = System.Web.HttpUtility.UrlDecode(AchNode!.Attribute("Routing")?.Value);
                }

                if (AchNode?.Attribute("Account") != null)
                {
                    ach_Web.Account = System.Web.HttpUtility.UrlDecode(AchNode!.Attribute("Account")?.Value);
                }

                if (AchNode?.Attribute("Participant_ID") != null)
                {
                    ach_Web.Participant_ID = System.Web.HttpUtility.UrlDecode(AchNode!.Attribute("Participant_ID")?.Value);
                }                

                return ach_Web;
            }
        }

        private static Model.ProcessPending.Schema.Ach_PPD? Ach_PPD(XDocument data)
        {
            var AchNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/PaySchemeData/PackagedContent/*[local-name()='ECML']/Payment/ACH");

            if (AchNode == null)
            {
                throw new IOTPException(ErrorCode.STO_CC_MISS_NODE);
            }
            else
            {
                if (AchNode?.Attribute("Participant_ID") == null)
                {
                    return null;
                }

                Model.ProcessPending.Schema.Ach_PPD ach_PPD = new();

                if (AchNode?.Attribute("Name") != null)
                {
                    ach_PPD.Name = System.Web.HttpUtility.UrlDecode(AchNode!.Attribute("Name")?.Value);
                }

                if (AchNode?.Attribute("Participant_ID") != null)
                {
                    ach_PPD.Participant_ID = System.Web.HttpUtility.UrlDecode(AchNode!.Attribute("Participant_ID")?.Value);
                }

                if (AchNode?.Attribute("Name") != null)
                {
                    ach_PPD.Header = System.Web.HttpUtility.UrlDecode(AchNode!.Attribute("Header")?.Value);
                }

                return ach_PPD;
            }
        }

        private static Revenue? Revenue(XDocument data)
        {
            var RevenueNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/PaySchemeData/PackagedContent/*[local-name()='ECML']/Revenue");

            if (RevenueNode == null)
            {
                throw new IOTPException(ErrorCode.STO_CC_MISS_NODE);
            }
            else
            {
                Revenue revenue = new Revenue();
                revenue.Account = new List<Account>();

                foreach (var AccountNode in RevenueNode.XPathSelectElements("Account"))
                {
                    if (AccountNode.XPathSelectElements("Merchant") != null)
                    {
                        var account = new Model.ProcessPending.Schema.Account();
                        var MerchantNode = AccountNode.XPathSelectElement("Merchant");

                        if (MerchantNode != null)
                        {
                            account.Merchant = MerchantNode?.Attribute("ID")?.Value;
                        }
                        var TerminalNode = AccountNode.XPathSelectElement("Terminal");

                        if (TerminalNode != null)
                        {
                            account.Terminal = TerminalNode?.Attribute("ID")?.Value;
                        }

                        var SplitNode = AccountNode.XPathSelectElement("Split");

                        if (SplitNode != null)
                        {
                            decimal amount;
                            if (decimal.TryParse(SplitNode?.Attribute("Amount")?.Value, out amount))
                            {
                                account.Amount = amount;
                            }
                        }
                        revenue.Account.Add(account);
                    }
                }
                return revenue;
            }
        }

        private static Status Status(XDocument data)
        {
            var StatusNode = data.XPathSelectElement("/IotpMessage/PayRespBlk/Status");

            if (StatusNode == null)
            {
                throw new IOTPException(ErrorCode.STO_TRANS_NODE_NOT_FOUND);
            }

            Status Status = new Status();

            var StatusDescAttribute = StatusNode.Attribute("StatusDesc");

            if (StatusDescAttribute == null)
            {
                throw new IOTPException(ErrorCode.STO_ACH_MISS_NODE);
            }
            Status.StatusDesc = StatusDescAttribute.Value;

            var StatusTypeAttribute = StatusNode.Attribute("StatusType");

            if (StatusTypeAttribute == null)
            {
                throw new IOTPException(ErrorCode.STO_ACH_MISS_NODE);
            }
            Status.StatusType = StatusTypeAttribute.Value;

            var ProcessStateAttribute = StatusNode.Attribute("ProcessState");

            if (ProcessStateAttribute == null)
            {
                throw new IOTPException(ErrorCode.STO_ACH_MISS_NODE);
            }
            Status.ProcessState = ProcessStateAttribute.Value;

            var CompletionCodeAttribute = StatusNode.Attribute("CompletionCode");

            if (CompletionCodeAttribute == null)
            {
                throw new IOTPException(ErrorCode.STO_ACH_MISS_NODE);
            }
            Status.CompletionCode = CompletionCodeAttribute.Value;

            return Status;
        }

        private static Model.ProcessPending.Schema.Banks? Banks(XDocument data)
        {
            Model.ProcessPending.Schema.Banks banks = new Banks();
            banks.Bank = new List<Model.ProcessPending.Schema.Bank>();

            foreach (var BankNode in data.XPathSelectElements("/IotpMessage/Bank"))
            {
                Model.ProcessPending.Schema.Bank bank = new Model.ProcessPending.Schema.Bank();

                var AuthCodeAttribute = BankNode.Attribute("AuthCode");

                if (AuthCodeAttribute == null)
                {
                    throw new IOTPException(ErrorCode.STO_ACH_MISS_NODE);
                }
                bank.AuthCode = AuthCodeAttribute.Value;

                var AccountTypeAttribute = BankNode.Attribute("AccountType");

                if (AccountTypeAttribute == null)
                {
                    throw new IOTPException(ErrorCode.STO_ACH_MISS_NODE);
                }
                bank.AccountType = int.Parse(AccountTypeAttribute.Value);

                var ResultIDAttribute = BankNode.Attribute("ResultID");

                if (ResultIDAttribute == null)
                {
                    throw new IOTPException(ErrorCode.STO_ACH_MISS_NODE);
                }
                bank.ResultID = ResultIDAttribute.Value;

                var TransIDAttribute = BankNode.Attribute("TransID");

                if (TransIDAttribute == null)
                {
                    throw new IOTPException(ErrorCode.STO_ACH_MISS_NODE);
                }
                bank.TransID = TransIDAttribute.Value;

                var TransStateAttribute = BankNode.Attribute("TransState");

                if (TransStateAttribute == null)
                {
                    throw new IOTPException(ErrorCode.STO_ACH_MISS_NODE);
                }
                bank.TransState = TransStateAttribute.Value;

                var TokenAttribute = BankNode.Attribute("Token");

                if (TokenAttribute == null)
                {
                    throw new IOTPException(ErrorCode.STO_ACH_MISS_NODE);
                }
                bank.Token = TokenAttribute.Value;

                banks.Bank.Add(bank);
            }
            return banks;
        }
    }
}
