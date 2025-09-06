using SLMS.Domain.Service.Interface.Report;

namespace SLMS.API.Services
{
    public static class GmailInitializer
    {
        public static async Task InitializeGmailAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var gmailService = scope.ServiceProvider.GetRequiredService<IGmailSenderService>() as GmailSenderService;
            var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();
            //await gmailService.InitializeAsync(env);
        }

    }
}
