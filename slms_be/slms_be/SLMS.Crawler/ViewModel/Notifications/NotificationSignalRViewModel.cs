using System;
using System.Collections.Generic;

namespace SLMS.Crawl.ViewModel.Notifications
{
    public class NotificationSignalRViewModel
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public string Title { get; set; }
        public List<string> UserIds { get; set; }
        public object Data { get; set; }
    }
} 