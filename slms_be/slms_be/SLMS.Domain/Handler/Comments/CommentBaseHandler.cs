using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Comments
{
    public class CommentBaseHandler:BaseHandler
    {
        protected CommentBaseHandler(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
