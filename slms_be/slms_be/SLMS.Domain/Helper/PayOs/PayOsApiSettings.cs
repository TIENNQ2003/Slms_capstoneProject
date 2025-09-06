namespace SLMS.Domain.Helper.PayOs
{
    public class PayOsApiSettings
    {
        public string ClientID { get; set; } = default!;
        public string ApiKey { get; set; } = default!;
        public string ChecksumKey { get; set; } = default!;
        public string BaseUrl { get; set; } = default!;
        public string ReturnUrl { get; set; } = default!;
        public string CancelUrl { get; set; } = default!;
        public string WebhookUrl { get; set; } = default!;
    }

}
