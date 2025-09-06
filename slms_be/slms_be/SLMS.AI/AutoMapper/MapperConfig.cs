using AutoMapper.Execution;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using System.Globalization;
using SLMS.AI.ViewModel.Kafka;
using Confluent.Kafka;

namespace SLMS.AI.AutoMapper
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<KafkaSettingsViewModel, ConsumerConfig>()
           .ForMember(dest => dest.GroupId, opt => opt.MapFrom(src => src.ConsumerGroupId))
           .ForMember(dest => dest.AutoOffsetReset, opt => opt.MapFrom(src => AutoOffsetReset.Latest));
        }
    }
}
