using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SLMS.Crawl.ViewModel.CrawlerGoogle;
using SLMS.Crawl.ViewModel.CrawlerTiktok;
using SLMS.Crawl.ViewModel.CrawlerYoutube;
using SLMS.Crawler.ViewModel.Kafka;
using SLMS.Crawl.ViewModel.Redis;
using SLMS.Crawler.AutoMapper;
using SLMS.Crawler.Command.CrawlerYoutube;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using SLMS.Crawler.Service.Implementation.CrawlerGoogle;
using SLMS.Crawler.Service.Implementation.CrawlerTiktok;
using SLMS.Crawler.Service.Implementation.CrawlerYoutube;
using SLMS.Crawler.Service.Interface.CrawlerGoogle;
using SLMS.Crawler.Service.Interface.CrawlerTiktok;
using SLMS.Crawler.Service.Interface.CrawlerYoutube;
using SLMS.Crawler.Service.Interface.Kafka;
using SLMS.Data.DBContext;
using SLMS.Data.Infrastructure.Implementation;
using SLMS.Data.Infrastructure.Interfaces;
using StackExchange.Redis;
using System.Reflection;
using Training.Data.Infrastructure.Implementation;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Crawler.Helper.CrawlingStatus;
using SLMS.Crawler.Handler.CrawlerGoogle;
using SLMS.Crawler.Service.Implementation.Kafka.Producer;
using SLMS.Crawler.Services.Implementation.Notifications;
using SLMS.Crawler.Helper.ApiKey;
using SLMS.Crawler.Helper.Quota;
using SLMS.Crawler.Helper.RequestTiktok;
using SLMS.Crawler.Helper.Notification;
using SLMS.Crawler.Helper.RequestYoutube;
using SLMS.Crawler.Helper.RequestGoogle;
using SLMS.Crawler.ViewModel.CrawlerGoogle;

namespace SLMS.Crawler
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

            // Add services to the container.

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
            builder.Services.Configure<TiktokApiSettings>(
            builder.Configuration.GetSection("TiktokApiSettings"));
            builder.Services.AddScoped<DbContext, SLMSDBContext>();
            var mapperConfig = new MapperConfiguration(mc => mc.AddProfile(new MapperConfig()));
            IMapper mapper = mapperConfig.CreateMapper();
            builder.Services.AddSingleton(mapper);
            builder.Services.Configure<YoutubeApiSettings>(builder.Configuration.GetSection("YoutubeApi"));
            builder.Services.Configure<GoogleApiSettings>(builder.Configuration.GetSection("GoogleApiSettings"));
            builder.Services.Configure<ApiKeyApiSettings>(builder.Configuration.GetSection("ApiKeyApiSettings"));
            builder.Services.Configure<GeminiApiSettings>(
            builder.Configuration.GetSection("GeminiApiSettings"));
            builder.Services.Configure<GoogleRapidApiSettings>(builder.Configuration.GetSection("GoogleRapidApi"));
            builder.Services.Configure<ApifySettings>(builder.Configuration.GetSection("Apify"));
            //Injection configuration
            builder.Services.AddHttpContextAccessor();
            //builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();
            //addService

            builder.Services.AddTransient<ICrawlerTiktokService, CrawlerTiktokService>();
            builder.Services.AddTransient<ICrawlerYoutubeService, CrawlerYoutubeService>();
            builder.Services.AddTransient<IGoogleNewsScraperService, GoogleNewsScraperService>();
            //builder.Services.AddTransient<IGeminiService, GeminiService>();
            builder.Services.AddScoped<CrawlingStatusHelper>();
            builder.Services.AddScoped<ApiKeyUsageHelper>();
            builder.Services.AddScoped<CalculateRequestTiktok>();
            builder.Services.AddScoped<CalculateRequestYoutube>();
            builder.Services.AddScoped<CalculateRequestGoogle>();
            builder.Services.AddScoped<SendNotification>();
            //builder.Services.AddScoped<CheckAndDecreaseBalanceHelper>();
            //builder.Services.AddScoped<CalculateCostCrawler>();

            builder.Services.AddTransient<IEventBusProducerService, KafkaProducerService>();

            builder.Services.AddHttpClient();
            builder.Services.AddMediatR(Assembly.GetExecutingAssembly(), typeof(GetChannelCommand).Assembly);
            builder.Services.Configure<KafkaSettingsViewModel>(builder.Configuration.GetSection("Kafka"));

            builder.Services.Configure<RedisSettings>(builder.Configuration.GetSection("Redis"));

            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var config = sp.GetRequiredService<IOptions<RedisSettings>>().Value;
                return ConnectionMultiplexer.Connect(config.ConnectionString);
            });
            builder.Services.AddSingleton<IEventBusProducerService>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<KafkaSettingsViewModel>>();
                var logger = sp.GetRequiredService<ILogger<Crawler.Service.Implementation.Kafka.Producer.KafkaProducerService>>();
                return new SLMS.Crawler.Service.Implementation.Kafka.Producer.KafkaProducerService(options, logger);
            });

            builder.Services.AddHostedService<Crawler.Service.Implementation.Kafka.Consumer.KafkaConsumerService>();
            builder.Services.AddHostedService<Crawler.Service.Implementation.Kafka.Consumer.KafkaCommentConsumerService>();
            builder.Services.AddMemoryCache();

            builder.Services.AddSignalR();
            builder.Services.AddTransient<SLMS.Crawler.Service.Interface.Notifications.INotificationService, SLMS.Crawler.Service.Implementation.Notifications.NotificationService>();
        }
    }
}
