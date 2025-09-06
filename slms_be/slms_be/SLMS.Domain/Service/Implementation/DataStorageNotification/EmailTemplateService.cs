using RazorLight;
using SLMS.Domain.Service.Interface.DataStorage;
using SLMS.Domain.ViewModel.StorageNotification;
 // namespace chứa StorageNotificationViewModel

namespace SLMS.TemplateEngine
{
    public class EmailTemplateService : IEmailTemplateService
    {
        private readonly RazorLightEngine _engine;

        public EmailTemplateService()
        {
            //var assembly = typeof(EmailTemplateService).AssembQly;

            //_engine = new RazorLightEngineBuilder()
            //     .UseFileSystemProject(Path.Combine(Directory.GetCurrentDirectory(), "Assets.Templates.StorageNotification"))
            //    .UseMemoryCachingProvider()
            //    .Build();

            //var templatesAssembly = System.Reflection.Assembly.Load("SLMS.EmailTemplates");

            //_engine = new RazorLightEngineBuilder()
            //    .UseEmbeddedResourcesProject(templatesAssembly, "SLMS.EmailTemplates.Templates")
            //    .UseMemoryCachingProvider()
            //    .EnableDebugMode() // Để debug dễ hơn
            //    .Build();

            var templatesPath = Path.Combine(AppContext.BaseDirectory, "Templates");

            _engine = new RazorLightEngineBuilder()
                .UseFileSystemProject(templatesPath)
                .UseMemoryCachingProvider()
                .EnableDebugMode()
                .Build();
        }

        public async Task<string> RenderStorageNotificationAsync(StorageNotificationViewModel model)
        {
            // Chỉ cần tên file không có folder nếu đã đúng namespace ở trên
            try
            {
                return await _engine.CompileRenderAsync("StorageNotification.cshtml", model: model);
            }
            catch (Exception ex)
            {
                // Log exception để debug
                Console.WriteLine($"Template rendering error: {ex.Message}");
                throw;
            }
        }
    }
}