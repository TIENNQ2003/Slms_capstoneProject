using SLMS.Entity.EntityModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace SLMS.AI.ViewModel.Balance
{
    public class BalanceNotificationViewModel
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }

        public decimal? Balance { get; set; }
    }
}
