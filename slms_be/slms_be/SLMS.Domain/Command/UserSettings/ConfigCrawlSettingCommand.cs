namespace SLMS.Domain.Command.UserSettings
{
    public class ConfigCrawlSettingCommand : ConfigUserSettingCommand
    {
        public bool? CrawlAll { get; set; }
    }
}

