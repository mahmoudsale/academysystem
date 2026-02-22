using System;
using System.Collections.Generic;
using System.Text;

namespace Academy.Models.Models
{
    public class UserNotification : EntityBase
    {
        public int NotificationId { get; set; }
        public Guid UserId { get; set; }
    }
}
