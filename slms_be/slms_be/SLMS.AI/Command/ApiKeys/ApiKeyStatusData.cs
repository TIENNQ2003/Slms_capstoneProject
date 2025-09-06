namespace SLMS.AI.Command.ApiKeys
{
    public class ApiKeyStatusData
    {
        public string MessageCode { get; set; }
        public string RequestId { get; set; }
        public string Status { get; set; }
        public string StatusCode { get; set; }
        public string Message { get; set; }
        public string ApiKeyId { get; set; }
        public object Result { get; set; } // Keep for backward compatibility

        // Thêm các field mới để truyền dữ liệu API key
        public int? ApiKeyStatus { get; set; } // 0: Active, 1: Warning, 2: Over limit
        public int? QuotaUsed { get; set; }
        public int? QuotaLimit { get; set; }
        public string LastCheckedAt { get; set; }

        // Hoặc dùng nested object
        public object ApiKeyData { get; set; }
    }
}
