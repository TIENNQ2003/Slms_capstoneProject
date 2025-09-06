using AutoMapper;
using Net.payOS;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SLMS.Data.DBContext;
using SLMS.Data.Infrastructure.Implementation;
using SLMS.Data.Infrastructure.Interfaces;
using SLMS.Domain.AutoMapper;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Service.Implementation.Objects;
using SLMS.Domain.Service.Interface.Objects;
using SLMS.Domain.Service.Implementation.Posts;
using SLMS.Domain.Service.Interface.Posts;
using System.Reflection;
using System.Text;
using Training.Data.Infrastructure.Implementation;
using Training.Data.Infrastructure.Interfaces;
using Google.Apis.Gmail.v1;
using Microsoft.Extensions.Options;
using Quartz;
using SLMS.Domain.Job;
using SLMS.Domain.Service.Auth;
using SLMS.API.Services;
using SLMS.Domain.Service.Interface.Topics;
using SLMS.Domain.Service.Implementation.Topics;
using SLMS.Domain.Service.Interface.Kafka;
using SLMS.Domain.Service.Interface.Comments;
using SLMS.Domain.Service.Implementation.Comments;
using SLMS.Domain.ViewModel.Kafka;
using SLMS.Domain.Service.Interface.CrawlerData;
using SLMS.Domain.Service.Implementation.CrawlerData;
using SLMS.Domain.ViewModel.Redis;
using StackExchange.Redis;
using SLMS.Domain.Service.Interface.ExportToExcel;
using SLMS.Domain.Service.Implementation.ExportToExcelService;
using SLMS.Domain.Service.Interface.Settings;
using SLMS.Domain.Service.Implementation.Settings;
using SLMS.Domain.Service.Implementation.User;
using SLMS.Domain.Service.Interface.User;
using Microsoft.Extensions.DependencyInjection;
using SLMS.Domain.Services.Implementation.Notifications;
using SLMS.Domain.Service.Implementation.Kafka.Producer;
using SLMS.Domain.Service.Interface.MediaEffectSummary;
using SLMS.Domain.Service.Implementation.MediaEffectSummary;
using SLMS.Domain.Service.Interface.Statistics;
using SLMS.Domain.Service.Implementation.Statistic;
using SLMS.Domain.Service.Interface.ExportToPowerpoint;
using SLMS.Domain.Service.Implementation.ExportToPowerpoint;
using SLMS.Domain.Helper.PayOs;
using SLMS.Domain.ViewModel.CrawlerTiktok;
using SLMS.Domain.Handler.Statistic;
using Microsoft.Extensions.FileProviders;
using DinkToPdf.Contracts;
using DinkToPdf;
using SLMS.Domain.Service.Implementation.UserSettings;
using SLMS.Domain.Service.Interface.UserSettings;
using SLMS.Domain.Service.Interface.Users;
using SLMS.Domain.Service.Implementation.Users;
using SLMS.Domain.Service.Interface.AdminStatistics.AdminSettings;
using SLMS.Domain.Service.Implementation.AdminStatistics.AdminSettings;
using SLMS.Domain.Helper.Email;
using SLMS.Domain.Service.Interface.Email;
using SLMS.Domain.Service.Implementation.Email;
using SLMS.Domain.Service.Implementation.Reports;
using SLMS.Domain.Service.Interface.Report;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.Service.Interface.ApiKeys;
using SLMS.Domain.Service.Implementation.ApiKeys;
using SLMS.Domain.Handler.Auth;
using SLMS.Domain.Service.Interface.Auth;
using SLMS.Domain.Service.Implementation.Auth;
using CloudinaryDotNet;
using SLMS.Domain.Service.Interface.ApiKeyUsages;
using SLMS.Domain.Service.Implementation.ApiKeyUsages;
using SLMS.Domain.Service.Interface.ConsultationForm;
using SLMS.Domain.Service.Implementation.ConsultationForm;
using SLMS.Domain.Service.Interface.ExportToPdf;
using SLMS.Domain.Service.Implementation.ExportToPdf;
using PdfSharp.Charting;
using QuestPDF.Infrastructure;
using SLMS.Domain.Helper.Statistic;
using SLMS.Domain.Service.Interface.ExportToPdf.Chart;
using SLMS.Domain.Service.Implementation.ExportToPdf.Chart;
using SLMS.Domain.Service.Implementation.DataStorageNotification;
using SLMS.Domain.Service.Interface.DataStorage;
using SLMS.TemplateEngine;
using RazorLight.Extensions;
using SLMS.Domain.Helper.SlmsSpring;
using SLMS.Domain.Service.Implementation.TopicDataUsages;
using SLMS.Domain.Service.Interface.TopicDataUsages;
using SLMS.API.Helper.Seeder;
using SLMS.Domain.ViewModel.Email; // Thêm using để sử dụng SeedData

namespace SLMS.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.WebHost.UseUrls("http://0.0.0.0:5279");
            QuestPDF.Settings.License = LicenseType.Community;
            AddServices(builder);

            // Add services to the container.
            var mapperCofig = new MapperConfiguration(mc => mc.AddProfile(
             new MapperConfig()
             ));
            IMapper mapper = mapperCofig.CreateMapper();

            builder.Services.AddSingleton(mapper);

            builder.Services.AddSingleton(provider =>
            {
                var configuration = provider.GetRequiredService<IConfiguration>();
                var payOsSettings = configuration.GetSection("PayOsApiSettings").Get<PayOsApiSettings>();

                return new PayOS(
                    payOsSettings.ClientID,
                    payOsSettings.ApiKey,
                    payOsSettings.ChecksumKey
                );
            });

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "SLMS API", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: 'Bearer {token}'",
                    Name = "Authorization",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });
                c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
                {
                    {
                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                        {
                            Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });
            });

            builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
            builder.Services.AddScoped<IReportService, ReportService>();
            //Sign up
            builder.Services.AddHttpClient<MailboxValidationService>();

            //builder.Services.AddCors(options =>
            //{
            //    options.AddPolicy("AllowAnyOriginPolicy",
            //        policy =>
            //        {
            //            policy.WithOrigins("http://localhost:5173",
            //                "https://slms-i5t01k9re-nguyentunguduongs-projects.vercel.app",
            //                "https://slms-2tdtf7xp5-nguyentunguduongs-projects.vercel.app",
            //                "https://29ce0dd3548f.ngrok-free.app")
            //                   .AllowAnyOrigin()
            //                  .AllowAnyHeader()
            //                  .AllowAnyMethod();

            //                  //.AllowCredentials();
            //        });
            //});

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAnyOriginPolicy",
                    policy =>
                    {
                        policy.AllowAnyOrigin()
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });

            var app = builder.Build();

            // Thực hiện seed data
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var context = services.GetRequiredService<SLMSDBContext>();
                    // Đảm bảo database được tạo nhưng không chạy migration tự động
                    await context.Database.EnsureCreatedAsync();
                    await SeedData.InitializeAsync(context);
                    Console.WriteLine("Seed data completed successfully.");
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An error occurred while seeding the database.");
                }
            }

            //Gmail Service
            Task.Run(async () =>
            {
                await GmailInitializer.InitializeGmailAsync(app.Services);
            }).GetAwaiter().GetResult();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseStaticFiles();
            app.UseStaticFiles(new StaticFileOptions
            {
                RequestPath = "/uploads",
                FileProvider = new PhysicalFileProvider(
               Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads"))
            });
            //app.UseCors("AllowFrontend");
            app.UseCors("AllowAnyOriginPolicy");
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
            builder.Services.Configure<PayOsApiSettings>(builder.Configuration.GetSection("PayOsApiSettings"));
            builder.Services.Configure<ApiKeyApiSettings>(builder.Configuration.GetSection("ApiKeyApiSettings"));
            builder.Services.Configure<EmailApiSettings>(builder.Configuration.GetSection("EmailApiSettings"));
            builder.Services.Configure<ApiKeyApiSettings>(builder.Configuration.GetSection("ApiKeyApiSettings"));
            builder.Services.Configure<SlmsSpring>(builder.Configuration.GetSection("SlmsSpring"));
            builder.Services.Configure<SystemSettings>(
                                    builder.Configuration.GetSection("SystemSettings"));
            //builder.Services.Configure<GoogleApiSettings>(builder.Configuration.GetSection("GoogleApiSettings"));
            //builder.Services.Configure<GeminiApiSettings>(
            //builder.Configuration.GetSection("GeminiApiSettings"));
            //builder.Services.Configure<GoogleRapidApiSettings>(builder.Configuration.GetSection("GoogleRapidApi"));
            //Injection configuration
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<AuthBaseHandler>();
            builder.Services.AddTransient<ExportReportHelper>();

            var cloudinaryUrl = builder.Configuration["CloudinarySettings:CloudinaryUrl"];
            var cloudinary = new Cloudinary(cloudinaryUrl);

            builder.Services.AddSingleton(cloudinary);

            builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

            //addService

            builder.Services.AddTransient<IObjectsService, ObjectsService>();
            builder.Services.AddTransient<IStatisticsService, StatisticsService>();
            builder.Services.AddTransient<ITopicService, TopicService>();
            //builder.Services.AddTransient<ICrawlerTiktokService, CrawlerTiktokService>();
            builder.Services.AddTransient<IPostService, PostService>();
            //builder.Services.AddTransient<ICrawlerYoutubeService, CrawlerYoutubeService>();
            //builder.Services.AddTransient<IGoogleNewsScraperService, GoogleNewsScraperService>();
            //builder.Services.AddTransient<ISerpApiService, SerpApiService>();
            //builder.Services.AddTransient<IGeminiService, GeminiService>();
            builder.Services.AddTransient<ICommentService, CommentService>();
            builder.Services.AddTransient<IMediaEffectSummaryService, MediaEffectSummaryService>();
            builder.Services.AddTransient<ICrawlerDataService, CrawlerDataService>();
            builder.Services.AddTransient<IExportToExcelService, ExportToExcelService>();
            builder.Services.AddTransient<IExportToPowerpointService, ExportToPowerpointService>();
            builder.Services.AddTransient<ISettingService, SettingService>();
            builder.Services.AddTransient<IUserSettingService, UserSettingService>();
            builder.Services.AddTransient<IUsersService, UsersService>();
            builder.Services.AddTransient<IAdminSettingService, AdminSettingService>();
            builder.Services.AddTransient<IEmailService, EmailService>();
            builder.Services.AddScoped<IGmailSenderService, GmailSenderService>();
            builder.Services.AddTransient<IApiKeyService, ApiKeyService>();
            builder.Services.AddTransient<IApiKeyUsageService, ApiKeyUsageService>();
            builder.Services.AddTransient<ITopicDataUsagesService, TopicDataUsagesService>();
            builder.Services.AddTransient<IAuthService, AuthService>();
            builder.Services.AddTransient<IConsultationService, ConsultationFormService>();
            builder.Services.AddTransient<IExportToPdfService, ExportToPdfService>();
            builder.Services.AddTransient<IExportReportService, ExportReportService>();
            builder.Services.AddTransient<IChartGenerationService, ChartGenerationService>();
            builder.Services.AddTransient<IChartConfigurationBuilder, ChartConfigurationBuilder>();
            builder.Services.AddTransient<IPdfGenerationService, PdfGenerationService>();
            builder.Services.AddTransient<StorageNotificationService>();
            builder.Services.AddTransient<IEmailTemplateService, EmailTemplateService>();

            builder.Services.AddTransient<IEventBusProducerService, KafkaProducerService>();

            //Job

            builder.Services.AddHttpClient();
            builder.Services.AddMediatR(Assembly.GetExecutingAssembly(), typeof(CreateObjectCommand).Assembly);
            builder.Services.Configure<KafkaSettingsViewModel>(builder.Configuration.GetSection("Kafka"));

            builder.Services.Configure<RedisSettings>(builder.Configuration.GetSection("Redis"));

            builder.Services.AddRazorLight()
                .UseEmbeddedResourcesProject(typeof(EmailTemplateService))
                .UseMemoryCachingProvider();

            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var config = sp.GetRequiredService<IOptions<RedisSettings>>().Value;
                return ConnectionMultiplexer.Connect(config.ConnectionString);
            });
            builder.Services.AddSingleton<IEventBusProducerService>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<KafkaSettingsViewModel>>();
                var logger = sp.GetRequiredService<ILogger<Domain.Service.Implementation.Kafka.Producer.KafkaProducerService>>();
                return new SLMS.Domain.Service.Implementation.Kafka.Producer.KafkaProducerService(options, logger);
            });
            builder.Services.AddMediatR(typeof(GetWordCloudByTopicHandler).Assembly);

            builder.Services.AddHostedService<Domain.Service.Implementation.Kafka.Consumer.KafkaCrawlingNotificationConsumerService>();
            builder.Services.AddHostedService<Domain.Service.Implementation.Kafka.Consumer.KafkaNotificationService>();
            builder.Services.AddHostedService<Domain.Service.Implementation.Kafka.Consumer.NegativeSentimentAlertConsumerService>();
            // builder.Services.AddHostedService<Domain.Service.Implementation.Kafka.Consumer.KafkaBalanceNotificationService>();
            //builder.Services.AddHostedService<Domain.Service.Implementation.Kafka.Consumer.KafkaCommentConsumerService>();
            builder.Services.AddMemoryCache();
            builder.Services.AddQuartz(q =>
            {
                q.UseMicrosoftDependencyInjectionJobFactory();

                var jobKey = new JobKey("AutoJob");
                q.AddJob<AutoJob>(opts => opts.WithIdentity(jobKey));

                q.AddTrigger(opts => opts
                    .ForJob(jobKey)
                    .WithIdentity("AutoJob-trigger")
                   //.WithCronSchedule("0 0/10 * * * ?")); 
                   .WithCronSchedule("0 0/10 * * * ?"));

                var reportJobKey = new JobKey("ScheduledReportQuartzJob");

                q.AddJob<ScheduledReportQuartzJob>(opts => opts.WithIdentity(reportJobKey));

                //Run every 50 minutes
                q.AddTrigger(opts => opts
                    .ForJob(reportJobKey)
                    .WithIdentity("ScheduledReportQuartzJob-trigger")
                    .WithCronSchedule("0 0/30 * * * ?"));
               // q.AddTrigger(opts => opts
               // .ForJob(reportJobKey)
               // .WithIdentity("ScheduledReportQuartzJob-trigger")
               //.WithCronSchedule("0 0/3 * * * ?"));


                var resetQuotaJobKey = new JobKey("ResetQuotaUsedJob");
                q.AddJob<ResetQuotaUsedJob>(opts => opts.WithIdentity(resetQuotaJobKey));
                q.AddTrigger(opts => opts
                    .ForJob(resetQuotaJobKey)
                    .WithIdentity("ResetQuotaUsedJob-trigger")
                    .WithCronSchedule("0 0 0 * * ?")); // every day at 00:00 UTC

                var cleanRedis = new JobKey("CleanRedisJob");
                q.AddJob<CleanRedisJob>(opts => opts.WithIdentity(cleanRedis));
                q.AddTrigger(opts => opts
                    .ForJob(cleanRedis)
                    .WithIdentity("CleanRedisJob-trigger")
                    .WithCronSchedule("0 0 2 * * ?"));
            });

            builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);
            //JWT Authentications
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                   .AddJwtBearer(options =>
                   {
                       var config = builder.Configuration;
                       options.TokenValidationParameters = new TokenValidationParameters
                       {
                           ValidateIssuer = true,
                           ValidateAudience = true,
                           ValidateLifetime = true,
                           ValidateIssuerSigningKey = true,
                           ValidIssuer = config["Jwt:Issuer"],
                           ValidAudience = config["Jwt:Audience"],
                           IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]))
                       };
                   });

            builder.Services.AddScoped<GmailSenderService>();   
            builder.Services.AddSingleton<IGmailSenderService, GmailSenderService>();

            builder.Services.AddSignalR();
            builder.Services.AddTransient<SLMS.Domain.Service.Interface.Notifications.INotificationService, SLMS.Domain.Service.Implementation.Notifications.NotificationService>();
        }
    }
}