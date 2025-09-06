using AutoMapper.Execution;
using SLMS.Domain.ViewModel.Objects;
using SLMS.Domain.ViewModel.Posts;
using SLMS.Domain.ViewModel.Topics;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using System.Globalization;
using SLMS.Domain.ViewModel.Comments;
using SLMS.Domain.ViewModel.Kafka;
using Confluent.Kafka;

namespace SLMS.Domain.AutoMapper
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<KafkaSettingsViewModel, ConsumerConfig>()
        .ForMember(dest => dest.GroupId, opt => opt.MapFrom(src => src.ConsumerGroupId))
        .ForMember(dest => dest.AutoOffsetReset, opt => opt.MapFrom(src => AutoOffsetReset.Latest));
            // CreateMap<VideoTiktokViewModel, Posts>()
            //.ForMember(dest => dest.ObjectId, opt => opt.MapFrom(src => Guid.NewGuid()))
            //.ForMember(dest => dest.Content, opt => opt.MapFrom(src => string.Empty))
            //.ForMember(dest => dest.SummaryContent, opt => opt.MapFrom(src => string.Empty))
            //.ForMember(dest => dest.ReactionDetail, opt => opt.MapFrom(src => string.Empty))
            //.ForMember(dest => dest.SentimentType, opt => opt.MapFrom(src => Sentiment.Neutral))
            //.ForMember(dest => dest.PostPlatform, opt => opt.MapFrom(src => Platform.Tiktok))
            //.ForMember(dest => dest.TopicId, opt => opt.Ignore()) // set bằng tay
            //.ForMember(dest => dest.Comments, opt => opt.Ignore())
            //.ForMember(dest => dest.Object, opt => opt.Ignore())
            //.ForMember(dest => dest.Topic, opt => opt.Ignore());

            // // PostViewModel -> Posts (Entity)
            // CreateMap<PostViewModel, Posts>()
            //     .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            //     .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            //     .ForMember(dest => dest.ObjectId, opt => opt.MapFrom(src => src.ObjectId))
            //     .ForMember(dest => dest.TopicId, opt => opt.MapFrom(src => src.TopicId))
            //     .ForMember(dest => dest.Object, opt => opt.Ignore()) // Không tự map Object
            //     .ForMember(dest => dest.Topic, opt => opt.MapFrom(src => src.Topic))
            //     .ForMember(dest => dest.Comments, opt => opt.Ignore());

            // // Posts -> PostViewModel
            // CreateMap<Posts, PostViewModel>()
            //     .ForMember(dest => dest.Object, opt => opt.MapFrom(src => src.Object))
            //     .ForMember(dest => dest.Topic, opt => opt.MapFrom(src => src.Topic));

            // ObjectViewModel ↔ Objects
            CreateMap<Objects, ObjectViewModel>()
             .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
             .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
             .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url))
             .ForMember(dest => dest.ObjectPlatform, opt => opt.MapFrom(src => src.ObjectPlatform))
             .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type))
             .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedDate))
             .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));

            // Chiều xuôi: ViewModel -> Entity
            CreateMap<ObjectViewModel, Objects>()
                .ForMember(dest => dest.Posts, opt => opt.Ignore())
                .ForMember(dest => dest.TopicObjects, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore()) // Nếu có navigation
                .ForMember(dest => dest.OriginId, opt => opt.Ignore()) // optional
                .ForMember(dest => dest.SecObjectId, opt => opt.Ignore()); // optional
                                                                           // //TopicViewModel -> Topic
            CreateMap<TopicViewModel, Topics>()
                .ForMember(dest => dest.Posts, opt => opt.Ignore())
                .ForMember(dest => dest.TopicSettings, opt => opt.MapFrom(src =>
                    src.SettingsList.Select(s => new TopicSettings
                    {
                        CrawlTime = s.CrawlTime,
                    })))
                .ForMember(dest => dest.TopicObjects, opt => opt.MapFrom(src =>
                    src.ObjectIds.Select(id => new TopicObjects { ObjectId = id })))
                .ForMember(dest => dest.TopicKeyWords, opt => opt.MapFrom(src =>
                    src.KeywordsList.Select(k => new TopicKeyWords { Keywords = k.Keyword })));
            //.ForMember(dest => dest.User, opt => opt.Ignore()
            //);

            //Topic -> TopicViewModel
            CreateMap<Topics, TopicViewModel>()
                .ForMember(dest => dest.ObjectIds, opt => opt.MapFrom(src =>
                    src.TopicObjects.Select(to => to.ObjectId)))
                .ForMember(dest => dest.KeywordsList, opt => opt.MapFrom(src =>
                    src.TopicKeyWords.Select(kw => new TopicKeywordResponseViewModel { Id = kw.Id, Keyword = kw.Keywords })))
                .ForMember(dest => dest.SettingsList, opt => opt.MapFrom(src =>
                    src.TopicSettings.Select(s => new TopicSettingViewModel
                    {
                        CrawlTime = s.CrawlTime,
                    })));

        }

        // CreateMap<Objects, ObjectViewModel>();

        // //TopicViewModel -> Topic
        // CreateMap<TopicViewModel, Topics>()
        //     .ForMember(dest => dest.Posts, opt => opt.Ignore())
        //     .ForMember(dest => dest.TopicSettings, opt => opt.MapFrom(src =>
        //         src.SettingsList.Select(s => new TopicSettings
        //         {
        //             CrawlTime = s.CrawlTime,
        //         })))
        //     .ForMember(dest => dest.TopicObjects, opt => opt.MapFrom(src =>
        //         src.ObjectIds.Select(id => new TopicObjects { ObjectId = id })))
        //     .ForMember(dest => dest.TopicKeyWords, opt => opt.MapFrom(src =>
        //         src.KeywordsList.Select(k => new TopicKeyWords { Keywords = k.Keyword })));
        //     //.ForMember(dest => dest.User, opt => opt.Ignore()
        //     //);

        // //Topic -> TopicViewModel
        // CreateMap<Topics, TopicViewModel>()
        //     .ForMember(dest => dest.ObjectIds, opt => opt.MapFrom(src =>
        //         src.TopicObjects.Select(to => to.ObjectId)))
        //     .ForMember(dest => dest.KeywordsList, opt => opt.MapFrom(src =>
        //         src.TopicKeyWords.Select(kw => new TopicKeywordResponseViewModel { Id = kw.Id, Keyword = kw.Keywords })))
        //     .ForMember(dest => dest.SettingsList, opt => opt.MapFrom(src =>
        //         src.TopicSettings.Select(s => new TopicSettingViewModel
        //         {
        //             CrawlTime = s.CrawlTime,
        //         })));


        // // VideoYoutubeViewModel -> PostViewModel
        // CreateMap<VideoYoutubeViewModel, PostViewModel>()
        //     .ForMember(dest => dest.OriginPostId, opt => opt.MapFrom(src => src.VideoId))
        //     .ForMember(dest => dest.OriginUrl, opt => opt.MapFrom(src => src.Link))
        //     .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
        //     .ForMember(dest => dest.Content, opt => opt.Ignore())
        //     .ForMember(dest => dest.SummaryContent, opt => opt.MapFrom(src => src.Summarize))
        //     .ForMember(dest => dest.ReactionCount, opt => opt.MapFrom(src => src.ReactionCount))
        //     .ForMember(dest => dest.ViewCount, opt => opt.MapFrom(src => src.ViewCount))
        //     .ForMember(dest => dest.ReactionDetail, opt => opt.Ignore())
        //     .ForMember(dest => dest.PublishDate, opt => opt.MapFrom(src => src.PublishedAt))
        //     .ForMember(dest => dest.Object, opt => opt.Ignore())
        //     .ForMember(dest => dest.Topic, opt => opt.Ignore())
        //     .ForMember(dest => dest.Id, opt => opt.Ignore())
        //     .ForMember(dest => dest.ObjectId, opt => opt.Ignore())
        //     .ForMember(dest => dest.TopicId, opt => opt.Ignore())
        //     .ForMember(dest => dest.IsActive, opt => opt.Ignore())
        //     .ForMember(dest => dest.SentimentType, opt => opt.MapFrom(src=>src.Sentiment))
        //     .ForMember(dest => dest.MediaEffectType, opt => opt.MapFrom(src=>src.MediaEffectType))
        //     .ForMember(dest => dest.MediaEffectSummary, opt => opt.MapFrom(src=>src.MediaEffectSummary))
        //     .ForMember(dest => dest.PostPlatform, opt => opt.Ignore());

        // // NewsArticleOutputDto -> Posts
        // CreateMap<NewsArticleOutputDto, Posts>()
        //     .ForMember(dest => dest.Id, opt => opt.Ignore())
        //     .ForMember(dest => dest.ObjectId, opt => opt.MapFrom(src => Guid.NewGuid()))
        //     .ForMember(dest => dest.TopicId, opt => opt.Ignore())
        //     .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
        //     .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.PlainTextContent))
        //     .ForMember(dest => dest.SummaryContent, opt => opt.MapFrom(src => src.Snippet))
        //     .ForMember(dest => dest.ReactionCount, opt => opt.MapFrom(src => 0))
        //     .ForMember(dest => dest.ReactionDetail, opt => opt.MapFrom(src => string.Empty))
        //     .ForMember(dest => dest.OriginUrl, opt => opt.MapFrom(src => src.Link))
        //     .ForMember(dest => dest.OriginPostId, opt => opt.MapFrom(src => src.Link))
        //     .ForMember(dest => dest.SentimentType, opt => opt.MapFrom(src => Sentiment.Neutral))
        //     .ForMember(dest => dest.PostPlatform, opt => opt.MapFrom(src => Platform.Website))
        //     .ForMember(dest => dest.PublishDate, opt => opt.MapFrom(src => DateTime.ParseExact(src.FormattedDate, "dd/MM/yyyy", CultureInfo.InvariantCulture)))
        //     .ForMember(dest => dest.Comments, opt => opt.Ignore())
        //     .ForMember(dest => dest.Object, opt => opt.Ignore())
        //     .ForMember(dest => dest.Topic, opt => opt.Ignore());

        // CreateMap<Comments, CommentViewModel>();

        // CreateMap<CommentViewModel, Comments>()
        //     .ForMember(dest => dest.Post, opt => opt.Ignore());

        // CreateMap<CommentYoutubeViewModel, Comments>()
        // .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.TextDisplay))
        // .ForMember(dest => dest.OriginCommentId, opt => opt.MapFrom(src => src.CommentId))
        // .ForMember(dest => dest.CommentUserName, opt => opt.MapFrom(src => src.Author))
        // .ForMember(dest => dest.CommentDate, opt => opt.MapFrom(src => src.PublishedAt))
        // .ForMember(dest => dest.ReactionCount, opt => opt.MapFrom(src => src.LikeCount))
        // .ForMember(dest => dest.ReplyCount, opt => opt.MapFrom(src => src.ReplyCount))
        // .ForMember(dest => dest.PostId, opt => opt.Ignore())
        // .ForMember(dest => dest.Post, opt => opt.Ignore());
    }
}
