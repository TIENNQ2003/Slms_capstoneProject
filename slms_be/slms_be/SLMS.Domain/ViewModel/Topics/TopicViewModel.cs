using System;
using System.Collections.Generic;
using SLMS.Domain.ViewModel.Topics;


﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SLMS.Entity.EntityModel;

namespace SLMS.Domain.ViewModel.Topics
{
    public class ObjectShortViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int ObjectPlatform { get; set; }
    }

    public class TopicViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid UserId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? LastCrawlDate { get; set; }
        public int SearchType { get; set; }
        public List<Guid> ObjectIds { get; set; }
        public List<ObjectShortViewModel> Objects { get; set; }
        public List<TopicKeywordResponseViewModel> KeywordsList { get; set; }
        public List<TopicSettingViewModel> SettingsList { get; set; }
        public DateTime? CrawlDateFrom { get; set; }
        public StatusCrawling? Status { get; set; }
        public bool? IsAutoCrawler { get; set; } = false;
    }
} 

