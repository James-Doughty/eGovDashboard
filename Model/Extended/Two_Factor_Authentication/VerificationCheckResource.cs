using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class VerificationCheckResource
    {
        //
        // Summary:
        //     The unique string that we created to identify the VerificationCheck resource.
        [JsonProperty("sid")]
        public string? Sid { get; set; }

        //
        // Summary:
        //     The SID of the [Service](https://www.twilio.com/docs/verify/api/service) the
        //     resource is associated with.
        [JsonProperty("service_sid")]
        public string? ServiceSid { get; set; }

        //
        // Summary:
        //     The SID of the [Account](https://www.twilio.com/docs/iam/api/account) that created
        //     the VerificationCheck resource.
        [JsonProperty("account_sid")]
        public string? AccountSid { get; set; }

        //
        // Summary:
        //     The phone number or [email](https://www.twilio.com/docs/verify/email) being verified.
        //     Phone numbers must be in [E.164 format](https://www.twilio.com/docs/glossary/what-e164).
        [JsonProperty("to")]
        public string? To { get; set; }

        [JsonProperty("channel")]
        public string? Channel { get; set; }

        //
        // Summary:
        //     The status of the verification. Can be: `pending`, `approved`, `canceled`, `max_attempts_reached`,
        //     `deleted`, `failed` or `expired`.
        [JsonProperty("status")]
        public string? Status { get; set; }

        //
        // Summary:
        //     Use \"status\" instead. Legacy property indicating whether the verification was
        //     successful.
        [JsonProperty("valid")]
        public bool? Valid { get; set; }

        //
        // Summary:
        //     The amount of the associated PSD2 compliant transaction. Requires the PSD2 Service
        //     flag enabled.
        [JsonProperty("amount")]
        public string? Amount { get; set; }

        //
        // Summary:
        //     The payee of the associated PSD2 compliant transaction. Requires the PSD2 Service
        //     flag enabled.
        [JsonProperty("payee")]
        public string? Payee { get; set; }

        //
        // Summary:
        //     The [ISO 8601](https://en.wikipedia.org/wiki/ISO_8601) date and time in GMT when
        //     the Verification Check resource was created.
        [JsonProperty("date_created")]
        public DateTime? DateCreated { get; set; }

        //
        // Summary:
        //     The [ISO 8601](https://en.wikipedia.org/wiki/ISO_8601) date and time in GMT when
        //     the Verification Check resource was last updated.
        [JsonProperty("date_updated")]
        public DateTime? DateUpdated { get; set; }

        //
        // Summary:
        //     List of error codes as a result of attempting a verification using the `sna`
        //     channel. The error codes are chronologically ordered, from the first attempt
        //     to the latest attempt. This will be an empty list if no errors occured or `null`
        //     if the last channel used wasn't `sna`.
        [JsonProperty("sna_attempts_error_codes")]
        public List<object>? SnaAttemptsErrorCodes { get; set; }
    }
}
