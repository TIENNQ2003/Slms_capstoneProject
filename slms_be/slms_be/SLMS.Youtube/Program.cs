using MediatR;
using Microsoft.EntityFrameworkCore;
using SLMS.Data.DBContext;
using SLMS.Data.Infrastructure.Implementation;
using SLMS.Data.Infrastructure.Interfaces;
using SLMS.Domain.Command.CrawlerTiktok;
using SLMS.Domain.Handler.CrawlerTiktok;
using SLMS.Domain.Service.Implementation.CrawlerTiktok;
using SLMS.Domain.Service.Implementation.CrawlerYoutube;
using SLMS.Domain.Service.Interface.CrawlerTiktok;
using SLMS.Domain.Service.Interface.CrawlerYoutube;
using SLMS.Domain.ViewModel.CrawlerYoutube;
using SLMS.Youtube.Configurations;
using System.Reflection;
using Training.Data.Infrastructure.Implementation;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Youtube
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            AddServices(builder);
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

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
        private static void AddServices(WebApplicationBuilder builder)
        {
            builder.Services.AddDbContext<SLMSDBContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")), ServiceLifetime.Transient);
            builder.Services.AddScoped<DbContext, SLMSDBContext>();
            builder.Services.Configure<YoutubeApiSettings>(builder.Configuration.GetSection("YoutubeApi"));
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();
            builder.Services.AddTransient<ICrawlerYoutubeService, CrawlerYoutubeService>();
            builder.Services.AddHttpClient();
            builder.Services.AddMediatR(Assembly.GetExecutingAssembly(), typeof(GetUserVideosCommand).Assembly);
        }
    }
}
