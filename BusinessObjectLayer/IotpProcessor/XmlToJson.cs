using Model.Iotp_Processor;
using Model.Iotp_Processor.Schema;
using System.Xml.Linq;
using System.Xml.XPath;

namespace BusinessObjectLayer.IotpProcessor
{
    public class XmlToJson() : IXmlToJson
    {
        public Iotp Convert(XDocument data)
        {
            Iotp iotp = new();

            iotp.IOTPTransId = IOTPTransId(data);
            iotp.IOTPTransType = IOTPTransType(data);
            iotp.Brand = Brand(data);
            iotp.Amount = Amount(data);
            iotp.BillTo = BillTo(data);
            iotp.Payment = Payment(data);
            iotp.Splits = Splits(data);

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
            var TransIdNode = data.XPathSelectElement("/IotpMessage/TransRefBlk/IOTPTransType");

            if (TransIdNode == null)
            {
                throw new IOTPException(ErrorCode.STO_UNKNOWN_TRANS_TYPE);
            }

            var IOTPTransTypeAttribute = TransIdNode.Attribute("IOTPTransType");

            if (IOTPTransTypeAttribute == null)
            {
                throw new IOTPException(ErrorCode.STO_UNKNOWN_TRANS_TYPE);
            }
            return IOTPTransTypeAttribute.Value;
        }

        private static string Brand(XDocument data)
        {
            var BrandListNode = data.XPathSelectElements("/IotpMessage/PayReqBlk/BrandList");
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
                return BrandRefNode.Value;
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
                var AmountNode = CurrencyAmountNode.Attribute("Amount");
                if (AmountNode == null)
                {
                    throw new IOTPException(ErrorCode.STO_CURR_AMOUNT_NOT_FOUND);
                }
                else
                {
                    return decimal.Parse(AmountNode.Value);
                }
            }
        }

        private static BillTo? BillTo(XDocument data)
        {
            var BillToNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/PaySchemeData/PackagedContent/*[local-name()='ECML']/BillTo");

            if (BillToNode == null)
            {
                return null;
            }
            else
            {
                BillTo billTo = new();

                var PostalNode = BillToNode.XPathSelectElement("Postal");
                if (PostalNode != null)
                {
                    var CountryCode = PostalNode.Attribute("CountryCode");
                    if (CountryCode != null)
                    {
                        billTo.Postal.CountryCode = System.Web.HttpUtility.UrlDecode(CountryCode.Value);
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

        private static Payment Payment(XDocument data)
        {
            var PaymentNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/PaySchemeData/PackagedContent/*[local-name()='ECML']/Payment");

            if (PaymentNode == null)
            {
                throw new IOTPException(ErrorCode.STO_CC_MISS_NODE);
            }
            else
            {
                Payment payment = new();

                var CardNode = PaymentNode.XPathSelectElement("/Card");

                var AchNode = PaymentNode.XPathSelectElement("/Ach");                               

                if (CardNode != null)
                {
                    payment.Card = Card(data);
                    payment.Terminal = Terminal(data);
                }
                else if (AchNode != null)
                {
                    payment.Ach_Web = Ach_Web(data);
                    payment.Ach_PPD = Ach_PPD(data);
                }

                return payment;
            }
        }

        private static Model.Iotp_Processor.Schema.Terminal? Terminal(XDocument data)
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
                Model.Iotp_Processor.Schema.Terminal terminal = new();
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
                        terminal.ExpDate = new Model.Iotp_Processor.Schema.ExpDate();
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

        private static Card? Card(XDocument data)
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

                Card card = new();
                if (CardNode?.Attribute("Profile") != null)
                {
                    card.Profile = new();
                    card.Profile.Id = CardNode?.Attribute("Profile")?.Value;

                    if (CardNode?.Attribute("AccountId") != null)
                    {
                        if (CardNode?.Attribute("AccountId") != null)
                        {
                            int accountId;
                            if (int.TryParse(CardNode?.Attribute("AccountId")?.Value, out accountId))
                            {
                                card.Profile.Account_Id = accountId;
                            }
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
                if (CardNode?.Attribute("Verification") != null)
                {
                    card.CVV = System.Web.HttpUtility.UrlDecode(CardNode!.Attribute("Verification")!.Value);
                }
                if (CardNode?.Attribute("Token") != null)
                {
                    card.Token = System.Web.HttpUtility.UrlDecode(CardNode!.Attribute("Token")!.Value);
                }
                if (CardNode?.Attribute("ExpDate") != null)
                {
                    var ExpDate = data.XPathSelectElement("/IotpMessage/PayReqBlk/PaySchemeData/PackagedContent/*[local-name()='ECML']/Payment/Card/ExpDate");

                    if (ExpDate != null)
                    {
                        card.ExpDate = new Model.Iotp_Processor.Schema.ExpDate();
                        if (ExpDate?.Attribute("Month") != null)
                        {
                            card.ExpDate.Month = int.Parse(ExpDate.Attribute("Month")!.Value);
                        }
                        if (ExpDate?.Attribute("Month") != null)
                        {
                            card.ExpDate.Year = int.Parse(ExpDate.Attribute("Year")!.Value);
                        }
                    }
                }
                return card;
            }
        }

        private static Ach_Web? Ach_Web(XDocument data)
        {
            var AchNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/PaySchemeData/PackagedContent/*[local-name()='ECML']/Payment/Ach");

            if (AchNode == null)
            {
                throw new IOTPException(ErrorCode.STO_CC_MISS_NODE);
            }
            else
            {
                if (AchNode?.Attribute("Participant_ID") != null)
                {
                    return null;
                }

                Ach_Web ach_Web = new();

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

                return ach_Web;
            }
        }

        private static Ach_PPD? Ach_PPD(XDocument data)
        {
            var AchNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/PaySchemeData/PackagedContent/*[local-name()='ECML']/Payment/Ach");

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

                Ach_PPD ach_PPD = new();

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

        private static IList<Split>? Splits(XDocument data)
        {
            var RevenueNode = data.XPathSelectElement("/IotpMessage/PayReqBlk/PaySchemeData/PackagedContent/*[local-name()='ECML']/Revenue");

            if (RevenueNode == null)
            {
                throw new IOTPException(ErrorCode.STO_CC_MISS_NODE);
            }
            else
            {
                IList<Split> splits = new List<Split>();

                foreach (var AccountNode in RevenueNode.XPathSelectElements("/Account"))
                {
                    if (AccountNode.XPathSelectElements("Merchant") != null)
                    {
                        var split = new Model.Iotp_Processor.Schema.Split();
                        var MerchantNode = AccountNode.XPathSelectElement("Merchant");

                        if (MerchantNode != null)
                        {
                            split.Merchant = MerchantNode?.Attribute("ID")?.Value;
                        }
                        var TerminalNode = AccountNode.XPathSelectElement("Terminal");

                        if (TerminalNode != null)
                        {
                            split.Terminal = TerminalNode?.Attribute("ID")?.Value;
                        }

                        var SplitNode = AccountNode.XPathSelectElement("Split");

                        if (SplitNode != null)
                        {
                            decimal amount;
                            if (decimal.TryParse(SplitNode?.Attribute("Amount")?.Value, out amount))
                            {
                                split.Amount = amount;
                            }
                        }

                    }
                }
                return splits;
            }
        }

    }
}

