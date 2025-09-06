using MediatR;
using SLMS.Crawl.ViewModel;
using System;
using System.ComponentModel.DataAnnotations;

namespace SLMS.Crawler.Command.Notifications
{
    public class DeleteNotificationCommand : IRequest<ResponseViewModel>
    {
        [Required]
        public Guid Id { get; set; }
    }
} 