using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class VerificationResource
    {
        //
        // Summary:
        //     The unique string that we created to identify the Verification resource.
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
        //     the Verification resource.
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
        //     Information about the phone number being verified.
        [JsonProperty("lookup")]
        public object? Lookup { get; set; }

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
        //     An array of verification attempt objects containing the channel attempted and
        //     the channel-specific transaction SID.
        [JsonProperty("send_code_attempts")]
        public List<object>? SendCodeAttempts { get; set; }

        //
        // Summary:
        //     The date and time in GMT when the resource was created specified in [RFC 2822](https://www.ietf.org/rfc/rfc2822.txt)
        //     format.
        [JsonProperty("date_created")]
        public DateTime? DateCreated { get; set; }

        //
        // Summary:
        //     The date and time in GMT when the resource was last updated specified in [RFC
        //     2822](https://www.ietf.org/rfc/rfc2822.txt) format.
        [JsonProperty("date_updated")]
        public DateTime? DateUpdated { get; set; }

        //
        // Summary:
        //     The set of fields used for a silent network auth (`sna`) verification. Contains
        //     a single field with the URL to be invoked to verify the phone number.
        [JsonProperty("sna")]
        public object? Sna { get; set; }

        //
        // Summary:
        //     The absolute URL of the Verification resource.
        [JsonProperty("url")]
        public string? Url { get; set; }
    }
}
