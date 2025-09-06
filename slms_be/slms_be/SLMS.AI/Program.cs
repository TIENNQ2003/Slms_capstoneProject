using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SLMS.AI.AutoMapper;
using SLMS.AI.Command.Gemini;
using SLMS.AI.Helper.Constant;
using SLMS.AI.Service.Implementation.Gemini;
using SLMS.AI.Service.Implementation.Notifications;
using SLMS.AI.Service.Implementation.User;
using SLMS.AI.Service.Interface.Gemini;
using SLMS.AI.Service.Interface.Kafka;
using SLMS.AI.Service.Interface.User;
using SLMS.Data.DBContext;
using SLMS.Data.Infrastructure.Implementation;
using SLMS.Data.Infrastructure.Interfaces;
using SLMS.AI.ViewModel.Kafka;
using SLMS.Domain.ViewModel.Redis;
using StackExchange.Redis;
using System.Reflection;
using Training.Data.Infrastructure.Implementation;
using Training.Data.Infrastructure.Interfaces;
using SLMS.AI.Helper.CrawlingStatus;
using SLMS.AI.Service.Interface.Gemini.GeminiTiktok;
using SLMS.AI.Service.Implementation.Gemini.GeminiTiktok;
using SLMS.AI.Service.Interface.Gemini.GeminiYoutube;
using SLMS.AI.Service.Implementation.Gemini.GeminiYoutube;
using SLMS.AI.Command.Gemini.GeminiTiktok;
using SLMS.AI.Service.Implementation.Kafka.Consumer.GeminiTiktok;
using SLMS.AI.Service.Implementation.Kafka.Consumer.GeminiYoutube;
using SLMS.AI.Service.Implementation.Kafka.Consumer.GeminiFacebook;
using SLMS.AI.Service.Interface.Gemini.GeminiFacebook;
using SLMS.AI.Service.Implementation.Gemini.GeminiFacebook;
using SLMS.AI.Service.Implementation.Kafka.Consumer.GeminiMediaEffectSummary;
using SLMS.AI.Service.Interface.Gemini.GeminiMediaEffectSummary;
using SLMS.AI.Service.Implementation.Gemini.GeminiMediaEffectSummary;
using SLMS.AI.Service.Implementation.Kafka.Consumer.GeminiGoogle;
using SLMS.AI.Service.Interface.Gemini.GeminiGoogle;
using SLMS.AI.Service.Implementation.Gemini.GeminiGoogle;
using SLMS.AI.Helper.ApiKey;
using SLMS.AI.Helper.Notification;
using SLMS.AI.Helper.TokenGemini;
using SLMS.AI.Service.Implementation.Kafka.Consumer.CheckApiKeyStatusConsumer;
using SLMS.AI.Service.Interface.ApiKey;
using SLMS.AI.Service.Implementation.ApiKey;
using SLMS.AI.Service.Implementation.Kafka.Producer;
namespace SLMS.AI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            AddServices(builder);
            // Add services to the container.
            var mapperCofig = new MapperConfiguration(mc => mc.AddProfile(
             new MapperConfig()
             ));
            IMapper mapper = mapperCofig.CreateMapper();
            builder.Services.AddSingleton(mapper);
            builder.Services.AddControllers();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.MapHub<NotificationHub>("/notificationHub", options =>
            {
                options.Transports = Microsoft.AspNetCore.Http.Connections.HttpTransportType.WebSockets |
                                     Microsoft.AspNetCore.Http.Connections.HttpTransportType.LongPolling;
            });
            app.Run();
        }
        private static void AddServices(WebApplicationBuilder builder)
        {
            builder.Services.AddDbContext<SLMSDBContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")), ServiceLifetime.Transient);
            builder.Services.AddScoped<DbContext, SLMSDBContext>();
            var mapperConfig = new MapperConfiguration(mc => mc.AddProfile(new MapperConfig()));
            IMapper mapper = mapperConfig.CreateMapper();
            builder.Services.AddSingleton(mapper);
            builder.Services.Configure<GeminiApiSettings>(
            builder.Configuration.GetSection("GeminiApiSettings"));
            builder.Services.Configure<ApiKeyApiSettings>(builder.Configuration.GetSection("ApiKeyApiSettings"));

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();
            builder.Services.AddTransient<IGeminiCommentSentimentTiktokService, GeminiCommentSentimentTiktokService>();
            builder.Services.AddTransient<IGeminiPostSentimentTiktokService, GeminiPostSentimentTiktokService>();
            builder.Services.AddTransient<IGeminiCommentSentimentYoutubeService, GeminiCommentSentimentYoutubeService>();
            builder.Services.AddTransient<IGeminiPostSentimentYoutubeService, GeminiPostSentimentYoutubeService>();
            builder.Services.AddTransient<IGeminiCommentSentimentFacebookService, GeminiCommentSentimentFacebookService>();
            builder.Services.AddTransient<IGeminiPostSentimentFacebookService, GeminiPostSentimentFacebookService>();
            builder.Services.AddTransient<IGeminiMediaEffectSummaryService, GeminiMediaEffectSummaryService>();
            builder.Services.AddTransient<IGeminiNewsService, GeminiNewsService>();
            builder.Services.AddTransient<IApiKeyService, ApiKeyService>();
            builder.Services.AddScoped<CrawlingStatusHelper>();
            builder.Services.AddScoped<SendNotification>();
            builder.Services.AddScoped<TokenGeminiHelper>();
            builder.Services.AddHttpClient();
            builder.Services.AddMediatR(Assembly.GetExecutingAssembly(), typeof(GetSentimentPostTiktokCommand).Assembly);
            builder.Services.Configure<KafkaSettingsViewModel>(builder.Configuration.GetSection("Kafka"));
            builder.Services.AddTransient<IEventBusProducerService, KafkaProducerService>();

            builder.Services.Configure<RedisSettings>(builder.Configuration.GetSection("Redis"));

            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var config = sp.GetRequiredService<IOptions<RedisSettings>>().Value;
                return ConnectionMultiplexer.Connect(config.ConnectionString);
            });
            builder.Services.AddSingleton<IEventBusProducerService>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<KafkaSettingsViewModel>>();
                var logger = sp.GetRequiredService<ILogger<AI.Service.Implementation.Kafka.Producer.KafkaProducerService>>();
                return new SLMS.AI.Service.Implementation.Kafka.Producer.KafkaProducerService(options, logger);
            });

            builder.Services.AddHostedService<GetSentimentOfCommentTiktokConsumerService>();
            builder.Services.AddHostedService<GetSentimentOfPostTiktokConsumerService>();
            builder.Services.AddHostedService<GetSentimentOfCommentYoutubeConsumerService>();
            builder.Services.AddHostedService<GetSentimentOfPostYoutubeConsumerService>();
            builder.Services.AddHostedService<GetSentimentOfCommentFacebookConsumerService>();
            builder.Services.AddHostedService<GetSentimentOfPostFacebookConsumerService>();
            builder.Services.AddHostedService<GetMediaEffectSummaryConsumer>();
            builder.Services.AddHostedService<GoogleNewsExtractConsumerService>();
            builder.Services.AddHostedService<GoogleNewsSentimentConsumerService>();
            builder.Services.AddHostedService<CheckApiKeyStatusConsumer>();
            builder.Services.AddMemoryCache();
            builder.Services.AddSignalR();
            builder.Services.AddTransient<SLMS.AI.Service.Interface.Notifications.INotificationService, SLMS.AI.Service.Implementation.Notifications.NotificationService>();
        }
    }
}
