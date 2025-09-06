using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SLMS.Domain.ViewModel.Kafka;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.CrawlerData
{
    public class CrawlerDataBaseHandler: BaseHandler
    {
        public readonly IServiceProvider _serviceProvider;
        public readonly KafkaSettingsViewModel _kafka;
        public CrawlerDataBaseHandler(IUnitOfWork unitOfWork,IHttpContextAccessor httpContext, IServiceProvider serviceProvider) : base(unitOfWork, httpContext)
        {
            _serviceProvider = serviceProvider;
            //if (kafkaOptions?.Value == null)
            //{
            //    Console.WriteLine("❌ kafkaOptions.Value is NULL – check appsettings.json and DI registration");
            //}
            //else
            //{
            //    _kafka = kafkaOptions.Value;
            //    Console.WriteLine($"✅ Kafka settings loaded: BootstrapServers = {kafkaOptions.Value.BootstrapServers}");
            //}
        }
    }
}
