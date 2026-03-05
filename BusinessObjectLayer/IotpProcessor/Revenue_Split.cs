using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace BusinessObjectLayer.IotpProcessor
{
    /// <summary>
    /// Handles revenue splitting logic based on merchant and terminal configurations.
    /// </summary>
    public class Revenue_Split : BusinessObjectLayer.IotpProcessor.IRevenue_Split
    {
        private readonly BusinessObjectLayer.IotpProcessor.IAccounts accounts;
        private readonly BusinessObjectLayer.IotpProcessor.IMerchant_Terminal merchant_Terminal;
        private readonly ILogger<Revenue_Split> logger;

        public Revenue_Split(
            BusinessObjectLayer.IotpProcessor.IAccounts accounts,
            BusinessObjectLayer.IotpProcessor.IMerchant_Terminal merchant_Terminal,
            ILogger<Revenue_Split> logger)
        {
            this.accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
            this.merchant_Terminal = merchant_Terminal ?? throw new ArgumentNullException(nameof(merchant_Terminal));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Splits the revenue based on merchant and terminal configuration.
        /// </summary>
        /// <param name="iotp">The IOTP schema containing payment and split info.</param>
        /// <returns>List of revenue splits by account type, ordered from highest to lowest amount.</returns>
        /// <exception cref="Model.Iotp_Processor.IOTPException">Thrown when validation fails.</exception>
        public IList<Model.Iotp_Processor.Revenue_Split> Split(Model.Iotp_Processor.Schema.Iotp iotp)
        {
            if (iotp?.Splits == null || iotp.Payment == null)
            {
                logger.LogWarning("Split aborted: IOTP.Splits or IOTP.Payment is null.");
                return new List<Model.Iotp_Processor.Revenue_Split>();
            }
            Validate_Split_Amount(iotp);

            logger.LogInformation("Starting revenue split process for {SplitCount} splits.", iotp.Splits.Count);

            var merchants = merchant_Terminal.Load();
            var accounts_list = accounts.Load();
            var account_lookup = accounts_list
            .Where(a => a.Id.HasValue)
            .ToDictionary(a => a.Id!.Value);


            var splits = new Dictionary<int, Model.Iotp_Processor.Revenue_Split>();

            foreach (var split in iotp.Splits)
            {
                try
                {
                    Validate_Split(split);

                    var merchant = merchants.FirstOrDefault(m => m.Merchant_Id == split.Merchant)
                        ?? throw new Model.Iotp_Processor.IOTPException(Model.Iotp_Processor.ErrorCode.STO_INVALID_MID_TID);

                    if (merchant.Terminals == null)
                        throw new Model.Iotp_Processor.IOTPException(Model.Iotp_Processor.ErrorCode.STO_INVALID_MID_TID);

                    var terminal = merchant.Terminals.FirstOrDefault(t => t.Terminal_Id == split.Terminal)
                        ?? throw new Model.Iotp_Processor.IOTPException(Model.Iotp_Processor.ErrorCode.STO_INVALID_MID_TID);

                    Validate_Terminal(terminal, iotp.Payment);

                    if (!terminal.Account_Type.HasValue)
                        throw new Model.Iotp_Processor.IOTPException(Model.Iotp_Processor.ErrorCode.STO_ACH_MISS_ACCT);

                    int account_type = terminal.Account_Type.Value;

                    if (split.Amount.HasValue)
                    {
                        decimal amount = split.Amount.Value;

                        if (splits.TryGetValue(account_type, out var existing_split))
                        {
                            existing_split.Amount += amount;
                        }
                        else
                        {
                            if (!account_lookup.TryGetValue(account_type, out var account))
                                throw new Model.Iotp_Processor.IOTPException(Model.Iotp_Processor.ErrorCode.STO_ACH_MISS_ACCT);

                            splits[account_type] = new Model.Iotp_Processor.Revenue_Split
                            {
                                Account_Type = account_type,
                                Amount = amount,
                                processor = account.Processor
                            };
                        }
                    }
                }
                catch (Model.Iotp_Processor.IOTPException ex)
                {
                    logger.LogError(ex, "Error processing split for Merchant {MerchantId}, Terminal {TerminalId}.", split.Merchant, split.Terminal);
                    throw;
                }
            }

            logger.LogInformation("Revenue split completed. Total accounts: {AccountCount}", splits.Count);

            return splits.Values
                         .OrderByDescending(o => o.Amount)
                         .ToList();
        }

        private void Validate_Split_Amount(Model.Iotp_Processor.Schema.Iotp iotp)
        {
            if (iotp.Amount != iotp.Splits?.Sum(s => s.Amount ?? 0))
            { 
                throw new Model.Iotp_Processor.IOTPException(Model.Iotp_Processor.ErrorCode.STO_SPLIT_SUM_NOT_EQUAL);
            }
        }

        /// <summary>
        /// Validates a single revenue split entry.
        /// </summary>
        /// <param name="split">Split entry to validate.</param>
        /// <exception cref="Model.Iotp_Processor.IOTPException">Thrown if merchant, terminal, or amount is invalid.</exception>
        private void Validate_Split(Model.Iotp_Processor.Schema.Split split)
        {
            if (split.Terminal == null || split.Merchant == null)
                throw new Model.Iotp_Processor.IOTPException(Model.Iotp_Processor.ErrorCode.STO_INVALID_MID_TID);

            if (!split.Amount.HasValue || split.Amount <= 0)
                throw new Model.Iotp_Processor.IOTPException(Model.Iotp_Processor.ErrorCode.STO_ZERO_OR_NEGATIVE_AMT);
        }

        /// <summary>
        /// Validates terminal restrictions against the payment method.
        /// </summary>
        /// <param name="terminal">Terminal to validate.</param>
        /// <param name="payment">Payment method to check against.</param>
        /// <exception cref="Model.Iotp_Processor.IOTPException">Thrown if payment method is locked on terminal.</exception>
        private void Validate_Terminal(Model.Iotp_Processor.Terminal terminal, Model.Iotp_Processor.Schema.Payment payment)
        {
            if (terminal.Lock_Credit_Card == true && payment.IsCreditCard == true)
                throw new Model.Iotp_Processor.IOTPException(Model.Iotp_Processor.ErrorCode.STO_LOCK_CC);

            if (terminal.Lock_ACH == true && payment.IsACH == true)
                throw new Model.Iotp_Processor.IOTPException(Model.Iotp_Processor.ErrorCode.STO_LOCK_ACH);
        }
    }
}
