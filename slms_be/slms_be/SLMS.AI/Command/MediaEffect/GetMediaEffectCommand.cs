namespace SLMS.AI.Command.MediaEffect
{
    public class GetMediaEffectCommand
    {
        public string MessageCode { get; set; }
        public string RequestId { get; set; }
        public string Status { get; set; }
        public string StatusCode { get; set; }
        public string Message { get; set; }
        public object Result { get; set; }
    }
}
