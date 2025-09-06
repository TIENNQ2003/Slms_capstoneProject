using MediatR;
using System;
using System.Collections.Generic;

namespace SLMS.Domain.Command.Topic
{
    public class DeleteTopicCommand : IRequest<bool>
    {
        public List<Guid> Ids { get; set; }
    }
} 